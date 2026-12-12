using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class WarColumns
    {
        public const string Header = "at_war,front_strength,front_supply,provinces_held,territory_share";

        public static IEnumerable<string> Cells(CountryWar war)
        {
            yield return war.AtWar ? "1" : "0";
            yield return Format(war.Strength);
            yield return Format(war.Supply);
            yield return war.Held.ToString(CultureInfo.InvariantCulture);
            yield return Format(war.Territory);
        }

        private static string Format(double value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
