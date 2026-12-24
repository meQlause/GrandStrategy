using System;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;

namespace GS.War
{
    public static class Annexation
    {
        public static void Transfer(TerritoryMap map, Countries countries, string provinceId, OccupationRules rules)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            string fromId = world.Owner(provinceId);
            string toId = world.Controller(provinceId);
            Countries all = countries ?? throw new ArgumentNullException(nameof(countries));
            double owned = world.OwnedBy(fromId).Sum(id => People(world, all, id));
            double fraction = owned > 0.0 ? People(world, all, provinceId) / owned : 0.0;
            Country from = all[fromId];
            foreach (string stockId in (rules ?? throw new ArgumentNullException(nameof(rules))).AnnexStocks)
            {
                all[toId].Ledger.Add(stockId, from.Ledger.Remove(stockId, from.Ledger.Get(stockId) * fraction));
            }

            world.Annex(provinceId, toId);
        }

        private static double People(TerritoryMap map, Countries countries, string provinceId) =>
            map.Province(provinceId).PopulationShare * HomeScale.Weight(map, countries, provinceId);
    }
}
