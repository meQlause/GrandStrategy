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
            double owned = world.OwnedBy(fromId).Sum(id => world.Province(id).PopulationShare);
            double fraction = owned > 0.0 ? world.Province(provinceId).PopulationShare / owned : 0.0;
            Countries all = countries ?? throw new ArgumentNullException(nameof(countries));
            Country from = all[fromId];
            foreach (string stockId in (rules ?? throw new ArgumentNullException(nameof(rules))).AnnexStocks)
            {
                all[toId].Ledger.Add(stockId, from.Ledger.Remove(stockId, from.Ledger.Get(stockId) * fraction));
            }

            world.Annex(provinceId, toId);
        }
    }
}
