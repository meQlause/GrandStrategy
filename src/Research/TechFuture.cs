namespace GS.Research
{
    public sealed class TechFuture
    {
        public TechFuture(double aliveShare, double firstYear, double lastYear)
        {
            AliveShare = aliveShare;
            FirstYear = firstYear;
            LastYear = lastYear;
        }

        public double AliveShare { get; }

        public double FirstYear { get; }

        public double LastYear { get; }

        public double StartSpan { get; set; }

        public double StartBend { get; set; } = 1.0;

        public double ShortStep { get; set; }

        public double LongStep { get; set; }

        public double DeadChance { get; set; }

        public double RiskyChance { get; set; }

        public double DriftFrom { get; set; }

        public double Drift { get; set; }
    }
}
