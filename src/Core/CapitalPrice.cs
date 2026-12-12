namespace GS.Core
{
    public sealed class CapitalPrice
    {
        public CapitalPrice(double perUnit, double scarcity)
        {
            PerUnit = perUnit;
            Scarcity = scarcity;
        }

        public double PerUnit { get; }

        public double Scarcity { get; }

        public double Price(double cost, double fill)
        {
            return PerUnit * cost * (1.0 + (Scarcity * (1.0 - fill)));
        }
    }
}
