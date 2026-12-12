using System;

namespace GS.Core
{
    public sealed class GradedBand
    {
        public GradedBand(double threshold, double floor)
        {
            Threshold = threshold;
            Floor = floor;
        }

        public double Threshold { get; }

        public double Floor { get; }

        public double Severity(double value)
        {
            return Math.Min(1.0, Math.Max(0.0, (Threshold - value) / (Threshold - Floor)));
        }
    }
}
