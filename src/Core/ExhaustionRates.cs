namespace GS.Core
{
    public sealed class ExhaustionRates
    {
        public ExhaustionRates(double perLoss, double perWeek, double perOccupied)
        {
            PerLoss = perLoss;
            PerWeek = perWeek;
            PerOccupied = perOccupied;
        }

        public double PerLoss { get; }

        public double PerWeek { get; }

        public double PerOccupied { get; }
    }
}
