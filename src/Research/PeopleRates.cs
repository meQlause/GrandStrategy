namespace GS.Research
{
    public sealed class PeopleRates
    {
        public PeopleRates(double researcherShare, double maxPull, double payScale)
        {
            ResearcherShare = researcherShare;
            MaxPull = maxPull;
            PayScale = payScale;
        }

        public double ResearcherShare { get; }

        public double MaxPull { get; }

        public double PayScale { get; }
    }
}
