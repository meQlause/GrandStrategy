namespace GS.Core
{
    public sealed class LivingConditions
    {
        public LivingConditions(double foodCoverage, double costOfLiving, double schooling, double prosperity)
        {
            FoodCoverage = foodCoverage;
            CostOfLiving = costOfLiving;
            Schooling = schooling;
            Prosperity = prosperity;
        }

        public double FoodCoverage { get; }

        public double CostOfLiving { get; }

        public double Schooling { get; }

        public double Prosperity { get; }
    }
}
