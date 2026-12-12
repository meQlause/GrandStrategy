using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ProductivityRule
    {
        public ProductivityRule(string metric, GradedBand band, IReadOnlyList<string> targets, double minMultiplier)
        {
            Metric = metric;
            Band = band;
            Targets = targets;
            MinMultiplier = minMultiplier;
        }

        public string Metric { get; }

        public GradedBand Band { get; }

        public IReadOnlyList<string> Targets { get; }

        public double MinMultiplier { get; }

        public double Multiplier(double value)
        {
            return 1.0 - (Band.Severity(value) * (1.0 - MinMultiplier));
        }
    }
}
