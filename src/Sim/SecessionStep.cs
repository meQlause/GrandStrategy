using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using Provinces = System.Collections.Generic.IReadOnlyList<string>;
using RegisterAction = System.Action<GS.Core.Country, string, GS.Data.SecessionRules>;

namespace GS.Sim
{
    internal sealed class SecessionStep
    {
        private readonly ModelSet _models;
        private readonly Breakaway _breakaway;
        private readonly CivilWarStep _civilWar;
        private readonly Dictionary<string, int> _lastYear = new Dictionary<string, int>();

        public SecessionStep(ModelSet models, long seed, RegisterAction register, Action<string>? onRevive = null)
        {
            _models = models;
            _breakaway = new Breakaway(models, seed, register, onRevive);
            _civilWar = new CivilWarStep(models, register);
        }

        public Breakaway Breakaway => _breakaway;

        public Func<string, bool> IsCollapsing { get; set; } = _ => false;

        public Provinces Step(int year)
        {
            SecessionRules? rules = _models.Focus?.Rules.Life.Secession;
            if (rules == null)
            {
                return Array.Empty<string>();
            }

            var events = new List<string>();
            var live = _models.LiveCountries().OrderBy(item => item.CountryId, StringComparer.Ordinal).ToList();
            foreach (Country parent in live.Where(item => !IsCollapsing(item.CountryId)))
            {
                string? note = Evaluate(parent, year, rules);
                if (note != null)
                {
                    events.Add(note);
                }
            }

            events.AddRange(_civilWar.Step(year, IsCollapsing));
            return events;
        }

        private string? Evaluate(Country parent, int year, SecessionRules rules)
        {
            string parentId = parent.CountryId;
            if (_lastYear.TryGetValue(parentId, out int last) && year - last < rules.CooldownYears)
            {
                return null;
            }

            TerritoryMap map = _models.War.Map;
            var owned = map.OwnedBy(parentId).ToList();
            var open = owned.Where(id => !map.IsOccupied(id)).ToList();
            if (owned.Count < rules.MinParentProvinces || open.Count < rules.MinParentProvinces)
            {
                return null;
            }

            string? triggerId = TriggerProvince(parentId, open, year, rules);
            if (triggerId == null)
            {
                return null;
            }

            List<string> provinces = Gather(triggerId, parentId, open.Count - 1, rules);
            _lastYear[parentId] = year;
            return _breakaway.Leave(year, parent, triggerId, provinces);
        }

        private string? TriggerProvince(string parentId, Provinces open, int year, SecessionRules rules)
        {
            ProvinceLife life = _models.Focus!.Life;
            string? best = null;
            double highest = -1.0;
            foreach (string id in open.OrderBy(item => item, StringComparer.Ordinal))
            {
                double pressure = life.Separatism(id);
                if (IsEligible(id, parentId, year, rules) && pressure > highest)
                {
                    highest = pressure;
                    best = id;
                }
            }

            return best;
        }

        private bool IsEligible(string provinceId, string parentId, int year, SecessionRules rules)
        {
            ProvinceLife life = _models.Focus!.Life;
            double pressure = life.Separatism(provinceId);
            double stability = _models.Society.Read(parentId).Stability;
            bool isAnnexed = life.Integration.IsForeignAnnexed(provinceId, _models.War.Map, parentId);
            if (isAnnexed && life.Integration.InAnnexGrace(provinceId, year, rules.AnnexGraceYears))
            {
                return false;
            }

            double bonus = life.Integration.PolicyOf(provinceId).SecessionBonus;
            return isAnnexed
                ? pressure >= rules.AnnexedThreshold + bonus && stability <= rules.MaxAnnexedStability
                : pressure >= rules.Threshold + bonus && stability <= rules.MaxParentStability;
        }

        private List<string> Gather(string triggerId, string parentId, int limit, SecessionRules rules)
        {
            TerritoryMap map = _models.War.Map;
            var selected = new List<string> { triggerId };
            var seen = new HashSet<string> { triggerId };
            var queue = new Queue<string>(selected);
            while (queue.Count > 0 && selected.Count < limit)
            {
                foreach (string next in map.Province(queue.Dequeue()).NeighbourIds.OrderBy(id => id))
                {
                    if (selected.Count < limit && seen.Add(next) && CanJoin(next, parentId, rules))
                    {
                        selected.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }

            return selected;
        }

        private bool CanJoin(string provinceId, string parentId, SecessionRules rules)
        {
            TerritoryMap map = _models.War.Map;
            if (map.Owner(provinceId) != parentId || map.IsOccupied(provinceId))
            {
                return false;
            }

            return _models.Focus!.Life.Separatism(provinceId) >= rules.NeighborThreshold;
        }
    }
}
