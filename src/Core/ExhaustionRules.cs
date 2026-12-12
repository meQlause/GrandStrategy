using System;

namespace GS.Core
{
    public sealed class ExhaustionRules
    {
        public ExhaustionRules(string stockId, ExhaustionRates rates, double half)
        {
            StockId = stockId;
            Rates = rates;
            Half = half;
        }

        public string StockId { get; }

        public ExhaustionRates Rates { get; }

        public double Half { get; }

        public double Security(double exhaustion, double population)
        {
            double scale = Math.Max(1.0, population) * Half;
            return 1.0 / (1.0 + (Math.Max(0.0, exhaustion) / scale));
        }
    }
}
