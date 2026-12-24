using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Society;
using Provinces = System.Collections.Generic.IReadOnlyList<string>;
using Registrar = System.Action<GS.Core.Country, string, GS.Data.SecessionRules>;

namespace GS.Sim
{
    internal sealed class CivilWarStep : Forkable
    {
        private ModelSet _models;
        private Registrar _register;
        private Dictionary<string, int> _lastYear = new Dictionary<string, int>();

        public CivilWarStep(ModelSet models, Registrar register)
        {
            _models = models;
            _register = register;
        }

        public void Connect(Registrar register) => _register = register;

        public List<string> Step(int year, Func<string, bool>? isCollapsing = null)
        {
            var events = new List<string>();
            CivilWarRules rules = _models.War.Rules.CivilWar;
            SecessionRules? secession = _models.Focus?.Rules.Life.Secession;
            if (!rules.IsActive || secession == null)
            {
                return events;
            }

            var calm = _models.LiveCountries().Where(item => isCollapsing?.Invoke(item.CountryId) != true);
            foreach (Country parent in calm)
            {
                string? note = TryCountry(parent, year, rules, secession);
                if (note != null)
                {
                    events.Add(note);
                }
            }

            return events;
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _lastYear = map.Copy(_lastYear);
        }

        private string? TryCountry(Country parent, int year, CivilWarRules rules, SecessionRules secession)
        {
            string id = parent.CountryId;
            if (_models.War.Book.IsAtWar(id) || InCooldown(id, year, rules.CooldownYears))
            {
                return null;
            }

            SocietyReading society = _models.Society.Read(id);
            if (!society.IsExtreme || society.ExtremeYears < rules.MinExtremeYears)
            {
                return null;
            }

            var open = _models.War.Map.OwnedBy(id).Where(prov => !_models.War.Map.IsOccupied(prov)).ToList();
            if (open.Count < rules.MinProvinces)
            {
                return null;
            }

            List<string> rebelProvinces = PickProvinces(id, open, rules.RebelShare);
            if (rebelProvinces.Count == 0 || rebelProvinces.Count >= open.Count)
            {
                return null;
            }

            _lastYear[id] = year;
            return SpawnRebel(year, parent, rebelProvinces, secession);
        }

        private bool InCooldown(string id, int year, int cooldown) =>
            _lastYear.TryGetValue(id, out int last) && year - last < cooldown;

        private List<string> PickProvinces(string parentId, Provinces open, double rebelShare)
        {
            int targetCount = Math.Max(1, Math.Min(open.Count - 1, (int)Math.Round(open.Count * rebelShare)));
            string seed = open.OrderByDescending(id => _models.Focus!.Life.Separatism(id)).ThenBy(id => id).First();
            var selected = new List<string> { seed };
            var seen = new HashSet<string> { seed };
            var queue = new Queue<string>(selected);
            while (queue.Count > 0 && selected.Count < targetCount)
            {
                foreach (string next in _models.War.Map.Province(queue.Dequeue()).NeighbourIds.OrderBy(id => id))
                {
                    bool valid = _models.War.Map.Owner(next) == parentId && !_models.War.Map.IsOccupied(next);
                    if (selected.Count < targetCount && seen.Add(next) && valid)
                    {
                        selected.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }

            return selected;
        }

        private string SpawnRebel(int year, Country parent, Provinces provinces, SecessionRules sec)
        {
            CivilWarRules rules = _models.War.Rules.CivilWar;
            string parentId = parent.CountryId;
            string rebelId = NextRebelId(parentId);
            double popShare = SecessionNaming.PopShare(_models, parentId, provinces);
            double fraction = Math.Clamp(popShare, 0.2, 0.65);
            StockLedger ledger = SecessionNaming.TransferStocks(parent.Ledger, fraction, sec, null);
            TransferMilitaryDefection(parent, ledger, rules);
            var capacities = parent.Capacities.ToDictionary(pair => pair.Key, pair => pair.Value * fraction);
            var rebel = new Country(rebelId, ledger, capacities, provinces.Select(_models.War.Map.Province).ToList());
            rebel.SetAge(parent.Age);
            HandOver(provinces, rebelId);
            _register(rebel, parentId, sec);
            _models.Depletion.TransferShare(parentId, rebelId, fraction);
            _models.Society.ResetStability(rebelId, rules.InitialStability);
            RelationBook rel = _models.Trade.Relations;
            SecessionNaming.PenalizeRelations(rel, rebelId, parentId, rules.RelationPenalty);
            _models.War.OpenCivilWar(year, parentId, rebelId);
            string stamp = year.ToString(CultureInfo.InvariantCulture);
            return stamp + " perang saudara: faksi " + rebelId + " memberontak di " + parentId;
        }

        private void TransferMilitaryDefection(Country parent, StockLedger rebelLedger, CivilWarRules rules)
        {
            SocietyReading society = _models.Society.Read(parent.CountryId);
            double militarySat = society.Satisfaction.GetValueOrDefault("militer", 0.5);
            double extra = Math.Max(0.0, 0.5 - militarySat) * rules.MilitaryDefectWeight;
            if (extra <= 0.0)
            {
                return;
            }

            string troops = _models.War.Rules.Stocks.TroopsId;
            rebelLedger.Add(troops, parent.Ledger.Remove(troops, parent.Ledger.Get(troops) * extra));
        }

        private void HandOver(Provinces provinces, string rebelId)
        {
            foreach (string id in provinces)
            {
                _models.War.Map.Annex(id, rebelId);
            }

            _models.Focus!.Life.Integration.EstablishCore(provinces, rebelId);
            _models.Focus.Life.ClearSeparatism(provinces);
        }

        private string NextRebelId(string parentId)
        {
            int index = 1;
            while (_models.ById.ContainsKey(parentId + "_faksi" + index.ToString(CultureInfo.InvariantCulture)))
            {
                index++;
            }

            return parentId + "_faksi" + index.ToString(CultureInfo.InvariantCulture);
        }
    }
}
