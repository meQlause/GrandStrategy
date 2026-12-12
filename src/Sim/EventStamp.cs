namespace GS.Sim
{
    public sealed class EventStamp
    {
        public EventStamp(int year, string countryId)
        {
            Year = year;
            CountryId = countryId;
        }

        public int Year { get; }

        public string CountryId { get; }
    }
}
