using System;

namespace GS.Core
{
    public sealed class CapitalRules
    {
        public CapitalRules(double initial, double cap, double rate, double floor)
        {
            Initial = initial;
            Cap = cap;
            Rate = rate;
            Floor = floor;
        }

        public double Initial { get; }

        public double Cap { get; }

        public double Rate { get; }

        public double Floor { get; }

        public double Accrual(double stability)
        {
            return Rate * Math.Max(0.0, stability - Floor) / (1.0 - Floor);
        }
    }
}
