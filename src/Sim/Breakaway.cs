using System;
using System.Linq;
using GS.Core;
using GS.Data;
using Provinces = System.Collections.Generic.IReadOnlyList<string>;
using RegisterAction = System.Action<GS.Core.Country, string, GS.Data.SecessionRules>;

namespace GS.Sim
{
    internal sealed class Breakaway : Forkable
    {
        private readonly long _seed;
        private ModelSet _models;
        private RegisterAction _register;
        private Action<string>? _onRevive;

        public Breakaway(ModelSet models, long seed, RegisterAction register, Action<string>? onRevive)
        {
            _models = models;
            _seed = seed;
            _register = register;
            _onRevive = onRevive;
        }

        public void Connect(RegisterAction register, Action<string>? onRevive)
        {
            _register = register;
            _onRevive = onRevive;
        }

        public string Leave(int year, Country parent, string triggerId, Provinces provinces)
        {
            string homeId = _models.War.Map.Home(triggerId);
            return IsDeadHome(homeId, parent.CountryId)
                ? Revive(year, parent, homeId, provinces)
                : Spawn(year, parent, triggerId, provinces);
        }

        protected override void Rewire(ForkMap map) => _models = map.Fork(_models);

        private bool IsDeadHome(string homeId, string parentId) =>
            homeId != parentId && !_models.IsLive(homeId) && _models.ById.ContainsKey(homeId);

        private string Revive(int year, Country parent, string homeId, Provinces provinces)
        {
            SecessionRules rules = _models.Focus!.Rules.Life.Secession!;
            Country revived = _models.ById[homeId];
            double share = SecessionNaming.PopShare(_models, parent.CountryId, provinces);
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

        private string Spawn(int year, Country parent, string triggerId, Provinces provinces)
        {
            SecessionRules rules = _models.Focus!.Rules.Life.Secession!;
            var key = new StreamKey(_seed, year, (int)(StableKey.Hash(triggerId) & 0x7FFFFFFF));
            string newId = SecessionNaming.NextId(_models, key, rules);
            double share = SecessionNaming.PopShare(_models, parent.CountryId, provinces);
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
