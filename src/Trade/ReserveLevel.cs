using System;
using GS.Core;

namespace GS.Trade
{
    public static class ReserveLevel
    {
        public static double Months(ReserveRules rules, double level)
        {
            ReserveRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            int last = checkedRules.Months.Count - 1;
            int index = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, level)) * last);
            return checkedRules.Months[index];
        }
    }
}
