using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;
using Outputs = System.Collections.Generic.IReadOnlyCollection<string>;

namespace GS.War
{
    public static class OccupationModifiers
    {
        public static double LostShare(TerritoryMap map, string homeId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            return world
                .Moved.Where(id => world.Home(id) == homeId && world.Controller(id) != homeId)
                .Sum(id => world.Province(id).ResourceShare);
        }

        public static double HeldShare(TerritoryMap map, string holderId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            return world
                .HeldBy(holderId)
                .Where(id => world.Home(id) != holderId)
                .Sum(id => world.Province(id).ResourceShare);
        }

        public static double Efficiency(TerritoryMap map, OccupationRates rates, string provinceId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            OccupationRates terms = rates ?? throw new ArgumentNullException(nameof(rates));
            bool isAnnexed = world.Owner(provinceId) == world.Controller(provinceId);
            return isAnnexed ? terms.AnnexEfficiency : terms.Efficiency;
        }

        public static void Apply(TerritoryMap map, Countries countries, OccupationRules rules, Outputs? recipes)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            OccupationRules terms = rules ?? throw new ArgumentNullException(nameof(rules));
            Countries members = countries ?? throw new ArgumentNullException(nameof(countries));
            var index = new OccupationIndex(world);

            foreach (Country country in members.Values)
            {
                country.Modifiers.RemoveSource(MilitaryKeys.OccupationSource);
                double kept = Math.Max(0.0, 1.0 - index.LostShare(country.CountryId));
                IReadOnlyList<string> provinces = index.HeldBy(country.CountryId);
                if (kept >= 1.0 && provinces.Count == 0)
                {
                    continue;
                }

                foreach (string recipeId in country.Capacities.Keys.Where(id => recipes?.Contains(id) != true))
                {
                    var possession = new Held(recipeId, provinces);
                    double gained = Gained(world, members, terms, possession);
                    if (gained > 0.0 || kept < 1.0)
                    {
                        country.Modifiers.Put(new Modifier(MilitaryKeys.OccupationSource, recipeId, kept, gained));
                    }
                }
            }
        }

        private static double Gained(TerritoryMap map, Countries countries, OccupationRules rules, Held held)
        {
            double total = 0.0;
            foreach (string id in held.Provinces)
            {
                bool hasHome = countries.TryGetValue(map.Home(id), out Country? home);
                bool hasHolder = countries.TryGetValue(map.Controller(id), out Country? holder);
                if (!hasHome || !hasHolder)
                {
                    continue;
                }

                IdentityProfile profile = holder.Identity;
                double output = home.Capacities.TryGetValue(held.RecipeId, out double capacity) ? capacity : 0.0;
                double rate = Efficiency(map, rules.Rates, id) * OccupationLevy.Resistance(map, rules, id, profile);
                total += output * map.Province(id).ResourceShare * rate;
            }

            return total;
        }
    }
}
