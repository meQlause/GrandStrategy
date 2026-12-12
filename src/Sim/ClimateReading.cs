namespace GS.Sim
{
    public sealed class ClimateReading
    {
        public ClimateReading(double co2, double temperatureDelta, double seaLevelMeters, double annualEmissions)
        {
            Co2 = co2;
            TemperatureDelta = temperatureDelta;
            SeaLevelMeters = seaLevelMeters;
            AnnualEmissions = annualEmissions;
        }

        public static ClimateReading Empty { get; } = new ClimateReading(0.0, 0.0, 0.0, 0.0);

        public double Co2 { get; }

        public double TemperatureDelta { get; }

        public double SeaLevelMeters { get; }

        public double AnnualEmissions { get; }
    }
}
