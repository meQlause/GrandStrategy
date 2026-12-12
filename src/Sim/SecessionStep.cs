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
        private readonly long _seed;
        private readonly RegisterAction _register;
        private readonly Action<string>? _onRevive;
        private readonly CivilWarStep _civilWar;
        private readonly Dictionary<string, int> _lastYear = new Dictionary<string, int>();

        public SecessionStep(ModelSet models, long seed, RegisterAction register, Action<string>? onRevive = null)
        {
            _models = models;
            _seed = seed;
            _register = register;
            _onRevive = onRevive;
            _civilWar = new CivilWarStep(models, register);
        }

        public Provinces Step(int year)
        {
            SecessionRules? rules = _models.Focus?.Rules.Life.Secession;
            if (rules == null)
            {
                return Array.Empty<string>();
            }

            var events = new List<string>();
            var live = _models.LiveCountries().OrderBy(item => item.CountryId, StringComparer.Ordinal).ToList();
            foreach (Country parent in live)
            {
                string? note = Evaluate(parent, year, rules);
                if (note != null)
                {
                    events.Add(note);
                }
            }

            events.AddRange(_civilWar.Step(year));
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
            string homeId = map.Home(triggerId);
            return IsDeadHome(homeId, parentId)
                ? ExecuteRevive(year, parent, homeId, provinces)
                : ExecuteSpawn(year, parent, triggerId, provinces);
        }

        private bool IsDeadHome(string homeId, string parentId) =>
            homeId != parentId && !_models.IsLive(homeId) && _models.ById.ContainsKey(homeId);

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

        private string ExecuteRevive(int year, Country parent, string homeId, Provinces provinces)
        {
            SecessionRules rules = _models.Focus!.Rules.Life.Secession!;
            Country revived = _models.ById[homeId];
            double share = SecessionNaming.PopShare(_models.War.Map, parent.CountryId, provinces, _models.Focus.Life);
            double fraction = Math.Min(1.0, rules.StockShareScale * share);
            SecessionNaming.ClearStocks(revived.Ledger, rules);
            SecessionNaming.TransferStocks(parent.Ledger, fraction, rules, revived.Ledger);
            _models.Depletion.TransferShare(parent.CountryId, homeId, share);
            HandOver(provinces, homeId);
            _models.Society.ResetStability(homeId, rules.InitialStability);
            _models.War.ClearAnnexBurden(homeId);
            SecessionNaming.ResetRevived(_models, homeId, parent.CountryId, year + rules.CooldownYears);
            _onRevive?.Invoke(homeId);
            SecessionNaming.PenalizeRelations(_models.Trade.Relations, homeId, parent.CountryId, rules.RelationPenalty);
            return SecessionNaming.RevivedLine(year, homeId, parent.CountryId, provinces);
        }

        private string ExecuteSpawn(int year, Country parent, string triggerId, Provinces provinces)
        {
            SecessionRules rules = _models.Focus!.Rules.Life.Secession!;
            var key = new StreamKey(_seed, year, (int)(StableKey.Hash(triggerId) & 0x7FFFFFFF));
            string newId = SecessionNaming.NextId(_models, key, rules);
            double share = SecessionNaming.PopShare(_models.War.Map, parent.CountryId, provinces, _models.Focus.Life);
            double fraction = Math.Min(1.0, rules.StockShareScale * share);
            StockLedger ledger = SecessionNaming.TransferStocks(parent.Ledger, fraction, rules, null);
            var capacities = parent.Capacities.ToDictionary(pair => pair.Key, pair => pair.Value * share);
            var created = new Country(newId, ledger, capacities, provinces.Select(_models.War.Map.Province).ToList());
            created.SetAge(parent.Age);
            HandOver(provinces, newId);
            _register(created, parent.CountryId, rules);
            _models.Depletion.TransferShare(parent.CountryId, newId, share);
            SecessionNaming.PenalizeRelations(_models.Trade.Relations, newId, parent.CountryId, rules.RelationPenalty);
            return SecessionNaming.SpawnedLine(year, newId, parent.CountryId, provinces);
        }

        private void HandOver(Provinces provinces, string targetId)
        {
            foreach (string id in provinces)
            {
                _models.War.Map.Annex(id, targetId);
            }

            _models.Focus!.Life.Integration.EstablishCore(provinces, targetId);
            _models.Focus.Life.ClearSeparatism(provinces);
        }
    }
}
