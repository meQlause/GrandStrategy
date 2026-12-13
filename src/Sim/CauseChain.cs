using System;
using System.Collections.Generic;
using System.Linq;
using Explain = System.Func<string, GS.Sim.CauseReport>;
using Links = System.Collections.Generic.IReadOnlyDictionary<string, string>;

namespace GS.Sim
{
    public static class CauseChain
    {
        public static IReadOnlyList<CauseRow> Build(Explain explain, Links links, CauseRow row, int depth)
        {
            Explain checkedExplain = explain ?? throw new ArgumentNullException(nameof(explain));
            CauseRow checkedRow = row ?? throw new ArgumentNullException(nameof(row));
            var chain = new List<CauseRow> { checkedRow };
            if (checkedRow.LinkedTopic.Length == 0)
            {
                return chain;
            }

            CauseReport next = checkedExplain(checkedRow.LinkedTopic);
            chain.AddRange(CauseRows.From(next, links).OrderByDescending(item => Math.Abs(item.Impact)).Take(depth));
            return chain;
        }
    }
}
