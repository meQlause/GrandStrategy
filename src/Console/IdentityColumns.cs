using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class IdentityColumns
    {
        public const string Header = "keragaman_identitas";

        public static IEnumerable<string> Cells(CountrySnapshot country)
        {
            yield return country.Diversity.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
