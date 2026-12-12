namespace GS.Sim
{
    public sealed class LegacyScore
    {
        public LegacyScore(string countryId, int peakYears, double averageScore, PowerRanking last)
        {
            CountryId = countryId;
            PeakYears = peakYears;
            AverageScore = averageScore;
            Last = last;
        }

        public string CountryId { get; }

        public int PeakYears { get; }

        public double AverageScore { get; }

        public PowerRanking Last { get; }
    }
}
