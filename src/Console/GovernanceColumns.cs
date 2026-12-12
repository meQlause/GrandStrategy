using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class GovernanceColumns
    {
        public const string Header = "rasio_lansia,inflasi,korupsi";

        public static IEnumerable<string> Cells(CountrySnapshot country)
        {
            yield return country.ElderlyShare.ToString("F4", CultureInfo.InvariantCulture);
            yield return country.Inflation.ToString("F4", CultureInfo.InvariantCulture);
            yield return country.Corruption.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
