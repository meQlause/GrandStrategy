namespace GS.Core
{
    public sealed class InterestCurve
    {
        public InterestCurve(double baseRate, double spread)
        {
            BaseRate = baseRate;
            Spread = spread;
        }

        public double BaseRate { get; }

        public double Spread { get; }

        public double Rate(double trust)
        {
            return BaseRate + (Spread * (1.0 - trust));
        }
    }
}
