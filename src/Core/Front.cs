namespace GS.Core
{
    public sealed class Front : Forkable
    {
        public Front(string sideA, string sideB, int startYear)
        {
            SideA = sideA;
            SideB = sideB;
            StartYear = startYear;
        }

        public string SideA { get; }

        public string SideB { get; }

        public int StartYear { get; }

        public double Balance { get; set; }

        public bool Involves(string countryId)
        {
            return SideA == countryId || SideB == countryId;
        }

        public string Other(string countryId)
        {
            return SideA == countryId ? SideB : SideA;
        }

        public Front Clone()
        {
            return new Front(SideA, SideB, StartYear) { Balance = Balance };
        }
    }
}
