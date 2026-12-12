namespace GS.Trade
{
    public sealed class PriceParts
    {
        public PriceParts(double world, double tariff, double scarcity, double level)
        {
            World = world;
            Tariff = tariff;
            Scarcity = scarcity;
            Level = level;
        }

        public double World { get; }

        public double Tariff { get; }

        public double Scarcity { get; }

        public double Level { get; }

        public double Domestic => World * Tariff * Scarcity * Level;
    }
}
