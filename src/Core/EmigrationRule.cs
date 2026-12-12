namespace GS.Core
{
    public sealed class EmigrationRule
    {
        public EmigrationRule(string metric, GradedBand band, double maxRate)
        {
            Metric = metric;
            Band = band;
            MaxRate = maxRate;
        }

        public string Metric { get; }

        public GradedBand Band { get; }

        public double MaxRate { get; }

        public double Rate(double value)
        {
            return Band.Severity(value) * MaxRate;
        }
    }
}
