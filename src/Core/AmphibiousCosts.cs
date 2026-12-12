namespace GS.Core
{
    public sealed class AmphibiousCosts
    {
        public AmphibiousCosts(double fleetWear, double fuelCost)
        {
            FleetWear = fleetWear;
            FuelCost = fuelCost;
        }

        public double FleetWear { get; }

        public double FuelCost { get; }
    }
}
