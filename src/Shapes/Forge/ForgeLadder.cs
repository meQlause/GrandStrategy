using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Shapes
{
    internal sealed class ForgeLadder
    {
        public ForgeLadder(IReadOnlyDictionary<string, float> known, IReadOnlyList<string> future)
        {
            Known = known;
            Future = future;
        }

        public IReadOnlyDictionary<string, float> Known { get; }
        public IReadOnlyList<string> Future { get; }

        public float Read(Func<string, bool> knows, ForgeReach reach)
        {
            float best = Known.Where(item => knows(item.Key)).Select(item => item.Value).DefaultIfEmpty(-1f).Max();
            int found = Future.Count(knows);
            if (found == 0)
            {
                return best;
            }

            float part = Math.Min(1f, found / (Future.Count * reach.Share));
            return Math.Max(best, reach.From + ((ForgeBook.LastAge - reach.From) * part));
        }
    }
}
