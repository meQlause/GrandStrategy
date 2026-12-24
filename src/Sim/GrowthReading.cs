using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class GrowthReading
    {
        internal GrowthReading(double rate, IReadOnlyList<CauseFactor> factors)
        {
            Rate = rate;
            Factors = factors;
        }

        public static GrowthReading Empty { get; } = new GrowthReading(0.0, new List<CauseFactor>());

        public double Rate { get; }

        public IReadOnlyList<CauseFactor> Factors { get; }
    }
}
