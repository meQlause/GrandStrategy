namespace GS.Core
{
    public sealed class PostwarOccupation : Forkable
    {
        public PostwarOccupation(string occupierId, string occupiedId, int startYear, int endYear)
        {
            OccupierId = occupierId;
            OccupiedId = occupiedId;
            StartYear = startYear;
            EndYear = endYear;
        }

        public string OccupierId { get; }

        public string OccupiedId { get; }

        public int StartYear { get; }

        public int EndYear { get; }

        public double Resistance { get; set; }

        public PostwarOccupation Clone() => (PostwarOccupation)MemberwiseClone();
    }
}
