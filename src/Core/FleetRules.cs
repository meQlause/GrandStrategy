namespace GS.Core
{
    public sealed class FleetRules
    {
        public FleetRules(string stockId, double fuelPerFleet)
        {
            StockId = stockId;
            FuelPerFleet = fuelPerFleet;
        }

        public string StockId { get; }

        public double FuelPerFleet { get; }
    }
}
