using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    public sealed class StockReport
    {
        public StockReport(Amounts levels, Amounts perCapita)
        {
            Levels = levels;
            PerCapita = perCapita;
        }

        public Amounts Levels { get; }

        public Amounts PerCapita { get; }
    }
}
