namespace GS.Core
{
    public sealed class GrowthPace
    {
        public GrowthPace(double frontierIncome, double frontierGrowth, double catchUp, double fadeYears)
        {
            FrontierIncome = frontierIncome;
            FrontierGrowth = frontierGrowth;
            CatchUp = catchUp;
            FadeYears = fadeYears;
        }

        public double FrontierIncome { get; }

        public double FrontierGrowth { get; }

        public double CatchUp { get; }

        public double FadeYears { get; }
    }
}
