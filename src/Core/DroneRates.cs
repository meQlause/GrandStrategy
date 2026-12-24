namespace GS.Core
{
    public sealed class DroneRates
    {
        public DroneRates(double launch, double kill, double wreck, double wear)
        {
            Launch = launch;
            Kill = kill;
            Wreck = wreck;
            Wear = wear;
        }

        public double Launch { get; }

        public double Kill { get; }

        public double Wreck { get; }

        public double Wear { get; }

        public double HalfPerTroop { get; set; } = 1.0;
    }
}
