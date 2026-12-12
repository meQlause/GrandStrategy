using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class MarketQuote
    {
        public MarketQuote(Amounts world, Amounts premium)
        {
            World = world;
            Premium = premium;
        }

        public Amounts World { get; }

        public Amounts Premium { get; }
    }
}
