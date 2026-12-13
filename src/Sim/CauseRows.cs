using System;
using System.Collections.Generic;
using System.Linq;
using Links = System.Collections.Generic.IReadOnlyDictionary<string, string>;

namespace GS.Sim
{
    public static class CauseRows
    {
        public static IReadOnlyList<CauseRow> From(CauseReport report, Links links)
        {
            CauseReport checkedReport = report ?? throw new ArgumentNullException(nameof(report));
            Links checkedLinks = links ?? throw new ArgumentNullException(nameof(links));
            return checkedReport.Factors.Select(factor => Row(checkedReport.Topic, factor, checkedLinks)).ToList();
        }

        private static CauseRow Row(string topic, CauseFactor factor, Links links)
        {
            string linked = links.TryGetValue(topic + "|" + factor.Label, out string? found) ? found : string.Empty;
            return new CauseRow(factor.Label, factor.Detail, factor.Impact, linked);
        }
    }
}
