using System.Collections.Generic;
using GS.Core;

namespace GS.Society
{
    internal static class BandRule
    {
        public static string Find(IReadOnlyList<StabilityBand> bands, double stability)
        {
            string name = bands[0].Name;
            foreach (StabilityBand band in bands)
            {
                if (stability >= band.Minimum)
                {
                    name = band.Name;
                }
            }

            return name;
        }
    }
}
