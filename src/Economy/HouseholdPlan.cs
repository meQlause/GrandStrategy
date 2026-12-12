namespace GS.Economy
{
    public sealed class HouseholdPlan
    {
        internal HouseholdPlan(double affordability, double comfortMoney, double costOfLiving)
        {
            Affordability = affordability;
            ComfortMoney = comfortMoney;
            CostOfLiving = costOfLiving;
        }

        public double Affordability { get; }

        public double CostOfLiving { get; }

        internal double ComfortMoney { get; }
    }
}
