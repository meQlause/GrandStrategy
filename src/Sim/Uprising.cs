using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using Group = System.Collections.Generic.List<string>;

namespace GS.Sim
{
    internal sealed class Uprising : Forkable
    {
        private ModelSet _models;
        private Breakaway _breakaway;

        public Uprising(ModelSet models, Breakaway breakaway)
        {
            _models = models;
            _breakaway = breakaway;
        }

        private RevoltRules Rules => _models.Content.Collapse!.Revolt;

        public List<string> Start(Country parent, CollapseState state, int year)
        {
            var lines = new List<string>();
            List<Group> groups = Groups(parent.CountryId);
            if (groups.Count == 0)
            {
                state.Fight = Besiege(parent);
                return lines;
            }

            foreach (Group group in groups)
            {
                lines.Add(_breakaway.Leave(year, parent, group[0], group));
                string rebelId = _models.War.Map.Owner(group[0]);
                Arm(parent, _models.ById[rebelId], groups.Count);
                _models.War.OpenCivilWar(year, parent.CountryId, rebelId);
                state.Rebels.Add(rebelId);
            }

            return lines;
        }

        public List<string> AtRisk(string countryId)
        {
            ProvinceLife? life = _models.Focus?.Life;
            TerritoryMap map = _models.War.Map;
            var open = map.OwnedBy(countryId).Where(id => !map.IsOccupied(id)).ToList();
            if (life == null || _models.Focus!.Rules.Life.Secession == null || open.Count < 2)
            {
                return new List<string>();
            }

            string seat = open.OrderBy(life.Separatism)
                .ThenByDescending(life.Share)
                .ThenBy(id => id, StringComparer.Ordinal)
                .First();
            return open.Where(id => id != seat && life.Separatism(id) >= Rules.MinSeparatism)
                .OrderByDescending(life.Separatism)
                .ThenBy(id => id, StringComparer.Ordinal)
                .ToList();
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _breakaway = map.Fork(_breakaway);
        }

        private List<Group> Groups(string parentId)
        {
            TerritoryMap map = _models.War.Map;
            var byHome = new Dictionary<string, Group>();
            var order = new List<Group>();
            foreach (string id in AtRisk(parentId))
            {
                string key = map.Home(id) == parentId ? id : map.Home(id);
                if (!byHome.TryGetValue(key, out Group? group))
                {
                    group = new Group();
                    byHome[key] = group;
                    order.Add(group);
                }

                group.Add(id);
            }

            var kept = order.Take(Rules.MaxFactions).ToList();
            for (int index = kept.Count; index < order.Count; index++)
            {
                kept[index % kept.Count].AddRange(order[index]);
            }

            return kept;
        }

        private void Arm(Country parent, Country rebel, int factions)
        {
            string troops = _models.War.Rules.Stocks.TroopsId;
            string people = _models.Content.World.Population.PopulationStockId;
            double total = parent.Ledger.Get(people) + rebel.Ledger.Get(people);
            double local = total > 0.0 ? rebel.Ledger.Get(people) / total : 0.0;
            double share = local + ((1.0 - local) * Rules.Defection / factions);
            rebel.Ledger.Add(troops, parent.Ledger.Remove(troops, parent.Ledger.Get(troops) * share));
        }

        private CapitalFight Besiege(Country parent)
        {
            WarRules war = _models.War.Rules;
            var fight = new CapitalFight(war.Combat.Battle.CaptureAt);
            fight.Join(parent, war, Rules.Defection);
            string people = _models.Content.World.Population.PopulationStockId;
            fight.Enlist(war, parent.Ledger.Remove(people, parent.Ledger.Get(people) * Rules.MilitiaShare));
            return fight;
        }
    }
}
