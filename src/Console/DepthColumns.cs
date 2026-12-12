using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class DepthColumns
    {
        public const string Header = "cadangan_sumber_daya,kualitas_sipil,penularan_krisis,brain_drain_peneliti";

        public static IEnumerable<string> Cells(CountrySnapshot country)
        {
            yield return Format(country.ResourceReserve);
            yield return Format(country.Finance.CivilQuality);
            yield return Format(country.Finance.Contagion);
            yield return Format(country.ResearcherBrainDrain);
        }

        private static string Format(double value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
