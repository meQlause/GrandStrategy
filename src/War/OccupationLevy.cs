using System;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;
using Map = GS.Core.TerritoryMap;
using Outputs = System.Collections.Generic.IReadOnlyCollection<string>;
using Rules = GS.Core.OccupationRules;

namespace GS.War
{
    public static class OccupationLevy
    {
        public static void Collect(Map map, Countries countries, Rules rules, Outputs? outputs)
        {
            Map world = map ?? throw new ArgumentNullException(nameof(map));
            Countries all = countries ?? throw new ArgumentNullException(nameof(countries));
            Rules terms = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!world.HasMoved)
            {
                return;
            }

            var bound = world.Moved.Where(world.IsOccupied).Where(id => IsBound(world, all, id));
            var stocks = terms.LevyStocks.Where(id => outputs?.Contains(id) != true).ToArray();
            foreach (string id in bound)
            {
                Country owner = all[world.Owner(id)];
                Country holder = all[world.Controller(id)];
                double fraction = world.Province(id).ResourceShare * terms.Rates.Levy;
                double efficiency = terms.Rates.Efficiency * Resistance(world, terms, id, holder.Identity);
                foreach (string stock in stocks)
                {
                    double taken = owner.Ledger.Remove(stock, owner.Ledger.Get(stock) * fraction);
                    holder.Ledger.Add(stock, taken * efficiency);
                }
            }
        }

        public static double LocalShare(Map map, Rules rules, string provinceId) =>
            LocalShare(map, rules, provinceId, null);

        public static double LocalShare(Map map, Rules rules, string provinceId, IdentityProfile? holder)
        {
            Map world = map ?? throw new ArgumentNullException(nameof(map));
            Rules terms = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!world.HasMoved)
            {
                return 1.0;
            }

            if (world.Controller(provinceId) == world.Home(provinceId) && !world.IsOccupied(provinceId))
            {
                return 1.0;
            }

            double efficiency = OccupationModifiers.Efficiency(world, terms.Rates, provinceId);
            if (!world.IsOccupied(provinceId))
            {
                return efficiency;
            }

            return efficiency * terms.Rates.Levy * Resistance(world, terms, provinceId, holder);
        }

        public static double Resistance(Map map, Rules rules, string provinceId, IdentityProfile? holder)
        {
            Map world = map ?? throw new ArgumentNullException(nameof(map));
            Rules terms = rules ?? throw new ArgumentNullException(nameof(rules));
            double sensitivity = terms.Identity.Get(IdentityKeys.Occupation);
            if (sensitivity <= 0.0 || holder == null || !world.IsOccupied(provinceId))
            {
                return 1.0;
            }

            double mismatch = world.Province(provinceId).Traits.Identity.Mismatch(holder);
            return Math.Max(0.1, 1.0 - (mismatch * sensitivity));
        }

        private static bool IsBound(Map map, Countries countries, string provinceId)
        {
            return countries.ContainsKey(map.Owner(provinceId)) && countries.ContainsKey(map.Controller(provinceId));
        }
    }
}
