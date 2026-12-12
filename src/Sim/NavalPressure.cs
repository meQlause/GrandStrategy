using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;

namespace GS.Sim
{
    internal sealed class NavalPressure
    {
        private readonly TerritoryMap _map;
        private readonly WarBook _book;
        private readonly WarRules _rules;
        private readonly Countries _countries;

        public NavalPressure(TerritoryMap map, WarBook book, WarRules rules, Countries countries)
        {
            _map = map;
            _book = book;
            _rules = rules;
            _countries = countries;
        }

        public double Read(string countryId, ProvinceEconomy? focus)
        {
            Front? front = _book.FrontOf(countryId);
            if (front == null || !_rules.IsActive || _rules.Combat.Field.Naval.MaxAccessLoss <= 0.0)
            {
                return 0.0;
            }

            string rival = front.Other(countryId);
            if (!_countries.TryGetValue(rival, out Country? attacker) || !_countries.ContainsKey(countryId))
            {
                return 0.0;
            }

            IReadOnlyList<SeaRoute> routes = SeaRoutes.Between(_map, _rules.Combat.Field.Naval, rival, countryId);
            if (routes.Count == 0)
            {
                return 0.0;
            }

            double exposure = routes
                .SelectMany(route => route.TargetPorts)
                .Select(portId => FocusWeight(portId, focus))
                .DefaultIfEmpty(0.0)
                .Max();
            double strength = FleetRule.Readiness(attacker.Ledger, _rules);
            double resistance = FleetRule.Readiness(_countries[countryId].Ledger, _rules);
            double advantage = FleetRule.Advantage(strength, resistance);
            return _rules.Combat.Field.Naval.MaxAccessLoss * exposure * advantage;
        }

        private double FocusWeight(string provinceId, ProvinceEconomy? focus)
        {
            string id = focus?.Read(provinceId) ?? string.Empty;
            return _rules.Combat.Field.Naval.FocusExposure.GetValueOrDefault(id);
        }
    }
}
