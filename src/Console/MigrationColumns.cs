using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Sim;

namespace GS.Console
{
    internal sealed class MigrationColumns
    {
        private readonly List<string> _countryIds;

        public MigrationColumns(IEnumerable<string> countryIds)
        {
            _countryIds = countryIds.ToList();
        }

        public string Header()
        {
            string pairs = string.Concat(_countryIds.Select(id => ",migr_" + id));
            return "migrants_out,migrants_in,refugees_out" + pairs;
        }

        public IEnumerable<string> Cells(MigrationReading migration)
        {
            yield return Format(migration.Left);
            yield return Format(migration.Received);
            yield return Format(migration.Outgoing.Where(flow => flow.IsRefugee).Sum(flow => flow.People));
            foreach (string id in _countryIds)
            {
                yield return Format(migration.Sent(id));
            }
        }

        private static string Format(double value)
        {
            return value.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
