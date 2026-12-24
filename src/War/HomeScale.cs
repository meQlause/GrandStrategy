using System;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;

namespace GS.War
{
    public static class HomeScale
    {
        public static double Weight(TerritoryMap map, Countries countries, string provinceId)
        {
            string homeId = (map ?? throw new ArgumentNullException(nameof(map))).Home(provinceId);
            Countries homes = countries ?? throw new ArgumentNullException(nameof(countries));
            double scale = homes.TryGetValue(homeId, out Country? home) ? home.Scale : 0.0;
            return scale > 0.0 ? scale : 1.0;
        }

        public static double Land(TerritoryMap map, Countries countries, string countryId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            return world.HeldBy(countryId).Sum(id => world.Province(id).ResourceShare * Weight(world, countries, id));
        }
    }
}
