using GS.Core;

namespace GS.Sim
{
    public sealed class DominanceEra : Forkable
    {
        public DominanceEra(string countryId, int startYear, int endYear)
        {
            CountryId = countryId;
            StartYear = startYear;
            EndYear = endYear;
        }

        public string CountryId { get; }

        public int StartYear { get; }

        public int EndYear { get; internal set; }

        public int Years => EndYear - StartYear + 1;
    }
}
