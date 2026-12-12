using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Actors
{
    public sealed class TermStart
    {
        public TermStart(int year, int number, Amounts metrics)
        {
            Year = year;
            Number = number;
            Metrics = metrics;
        }

        public int Year { get; }

        public int Number { get; }

        public Amounts Metrics { get; }
    }
}
