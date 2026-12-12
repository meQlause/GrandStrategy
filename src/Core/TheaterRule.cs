using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class TheaterRule
    {
        public TheaterRule(string stockId, double cost, double support, Amounts damage)
        {
            StockId = stockId;
            Cost = cost;
            Support = support;
            Damage = damage;
        }

        public TheaterDefense Defense { get; private set; } = TheaterDefense.None;

        public string StockId { get; }

        public double Cost { get; }

        public double Support { get; }

        public Amounts Damage { get; }

        public TheaterRule WithDefense(TheaterDefense defense)
        {
            return new TheaterRule(StockId, Cost, Support, Damage) { Defense = defense };
        }
    }
}
