namespace GS.Data
{
    public sealed class StockDefinition
    {
        public StockDefinition(string id, string name, double decayRate)
        {
            StockId = id;
            Name = name;
            DecayRate = decayRate;
        }

        public string StockId { get; }

        public string Name { get; }

        public double DecayRate { get; }
    }
}
