namespace GS.Core
{
    public sealed class SupplyRules
    {
        public SupplyRules(double ammoPerStrength, double fuelPerStrength, double floor, double collapseBelow)
        {
            AmmoPerStrength = ammoPerStrength;
            FuelPerStrength = fuelPerStrength;
            Floor = floor;
            CollapseBelow = collapseBelow;
        }

        public double AmmoPerStrength { get; }

        public double FuelPerStrength { get; }

        public double Floor { get; }

        public double CollapseBelow { get; }
    }
}
