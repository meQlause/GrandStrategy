using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class ClimateColumns
    {
        public const string Header = "suhu_global,co2_global,muka_laut";

        public static IEnumerable<string> Cells(ClimateReading climate)
        {
            yield return climate.TemperatureDelta.ToString("F4", CultureInfo.InvariantCulture);
            yield return climate.Co2.ToString("F4", CultureInfo.InvariantCulture);
            yield return climate.SeaLevelMeters.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
