namespace GS.Sim
{
    public sealed class OccupationReading
    {
        internal OccupationReading(string occupierId, string occupiedId)
        {
            OccupierId = occupierId;
            OccupiedId = occupiedId;
        }

        public string OccupierId { get; }

        public string OccupiedId { get; }

        public int StartYear { get; internal set; }

        public int EndYear { get; internal set; }

        public double Resistance { get; internal set; }

        public double YearlyTribute { get; internal set; }

        public double YearlyCost { get; internal set; }
    }
}
