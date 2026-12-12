using System.Collections.Generic;
using System.Linq;
using Levels = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class MigrationPush
    {
        public MigrationPush(IReadOnlyList<PushFactor> factors, double maxRate, double refugeeFactor)
        {
            Factors = factors;
            MaxRate = maxRate;
            RefugeeFactor = refugeeFactor;
        }

        public IReadOnlyList<PushFactor> Factors { get; }

        public double MaxRate { get; }

        public double RefugeeFactor { get; }

        public double Severity(Levels levels)
        {
            double total = Factors.Sum(factor => factor.Weight);
            double sum = Factors.Sum(factor => factor.Weight * factor.Band.Severity(levels[factor.Key]));
            return total > 0.0 ? sum / total : 0.0;
        }

        public double Rate(Levels levels, bool isCrisis)
        {
            return System.Math.Min(1.0, Severity(levels) * MaxRate * (isCrisis ? RefugeeFactor : 1.0));
        }
    }
}
