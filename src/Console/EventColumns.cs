using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class EventColumns
    {
        public const string Header = "events";

        public static IEnumerable<string> Cells(CountrySnapshot country)
        {
            yield return country.GameEvents.Count.ToString(CultureInfo.InvariantCulture);
        }
    }
}
