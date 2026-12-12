using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using Technology = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal static class FocusChoice
    {
        public static bool Eligible(ProvinceFocusPackage package, Country country, Technology? technology)
        {
            FocusAffinity affinity = package.Affinity;
            return affinity.Stocks.All(item => country.Ledger.Get(item.Key) >= item.Value)
                && affinity.Technology.All(item => (technology?.GetValueOrDefault(item.Key) ?? 0) >= item.Value);
        }

        public static double Score(FocusAffinity affinity, Province province)
        {
            return affinity.Terrain.GetValueOrDefault(province.Terrain)
                + (province.PopulationShare * affinity.Population)
                + (province.ResourceShare * affinity.Resources);
        }
    }
}
