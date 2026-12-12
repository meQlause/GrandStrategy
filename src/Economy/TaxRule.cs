using System;
using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Economy
{
    internal static class TaxRule
    {
        public static double Flat(double basis, double rate)
        {
            return Math.Max(0.0, basis) * rate;
        }

        public static double Corporate(Amounts valueAdded, Amounts rates, double profit)
        {
            double due = 0.0;
            foreach (KeyValuePair<string, double> item in valueAdded)
            {
                due += rates.TryGetValue(item.Key, out double rate) ? item.Value * rate : 0.0;
            }

            return Math.Min(Math.Max(0.0, profit), due);
        }
    }
}
