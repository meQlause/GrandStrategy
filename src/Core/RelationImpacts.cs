namespace GS.Core
{
    public sealed class RelationImpacts
    {
        public RelationImpacts(double sanction, double ban, double tariff, double trade)
        {
            Sanction = sanction;
            Ban = ban;
            Tariff = tariff;
            Trade = trade;
        }

        public double Sanction { get; }

        public double Ban { get; }

        public double Tariff { get; }

        public double Trade { get; }
    }
}
