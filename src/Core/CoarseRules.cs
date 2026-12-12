namespace GS.Core
{
    public sealed class CoarseRules
    {
        public CoarseRules(double share, int horizonYears, int intervalYears)
        {
            Share = share;
            HorizonYears = horizonYears;
            IntervalYears = intervalYears;
        }

        public double Share { get; }

        public int HorizonYears { get; }

        public int IntervalYears { get; }
    }
}
