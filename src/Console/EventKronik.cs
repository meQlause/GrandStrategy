using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Console
{
    internal static class EventKronik
    {
        public static IEnumerable<string> Lines(CountrySnapshot country)
        {
            return country.GameEvents.Select(Text);
        }

        private static string Text(EventRecord item)
        {
            string label = item.Label == item.EventId ? string.Empty : " (" + item.Label + ")";
            string place = item.ScopeId == item.CountryId ? string.Empty : " di " + item.ScopeId;
            string outcome = item.IsIgnored ? "diabaikan" : "pilih '" + item.ChoiceName + "'";
            return "event " + item.EventId + label + place + ": " + outcome;
        }
    }
}
