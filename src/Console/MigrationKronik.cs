using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal sealed class MigrationKronik
    {
        private static readonly CultureInfo Local = new CultureInfo("id-ID");

        private readonly double _share;
        private readonly HashSet<string> _large = new HashSet<string>();

        public MigrationKronik(double share)
        {
            _share = share;
        }

        public IEnumerable<string> Notable(CountrySnapshot country, IReadOnlyDictionary<string, double> populations)
        {
            foreach (MigrationFlow flow in country.Migration.Outgoing)
            {
                string pair = flow.Origin + ">" + flow.Target;
                bool isLarge = flow.People >= _share * populations[flow.Target];
                if (isLarge && _large.Add(pair))
                {
                    yield return Line(flow);
                }
                else if (!isLarge)
                {
                    _large.Remove(pair);
                }
            }
        }

        private static string Line(MigrationFlow flow)
        {
            string people = flow.People.ToString("N0", Local);
            string kind = flow.IsRefugee ? "pengungsi" : "migran";
            string cause = flow.IsRefugee ? "krisis, " : string.Empty;
            return people
                + " "
                + kind
                + " "
                + flow.Origin
                + " → "
                + flow.Target
                + "; penyebab: "
                + cause
                + flow.Cause.Replace('_', ' ');
        }
    }
}
