namespace GS.Core
{
    public sealed class SecondStrikeRules
    {
        public SecondStrikeRules(double minStock, double retaliateFraction, double retaliateWarheads)
        {
            MinStock = minStock;
            RetaliateFraction = retaliateFraction;
            RetaliateWarheads = retaliateWarheads;
        }

        public static SecondStrikeRules None { get; } = new SecondStrikeRules(0.0, 0.0, 0.0);

        public double MinStock { get; }

        public double RetaliateFraction { get; }

        public double RetaliateWarheads { get; }
    }
}
