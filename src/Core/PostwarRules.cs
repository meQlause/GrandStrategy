namespace GS.Core
{
    public sealed class PostwarRules
    {
        public PostwarRules(int years, double incomeShare, GarrisonRules garrison, double resistancePerYear)
        {
            Years = years;
            IncomeShare = incomeShare;
            Garrison = garrison;
            ResistancePerYear = resistancePerYear;
        }

        public static PostwarRules None { get; } = new PostwarRules(0, 0.0, GarrisonRules.None, 0.0);

        public int Years { get; }

        public double IncomeShare { get; }

        public GarrisonRules Garrison { get; }

        public double ResistancePerYear { get; }
    }
}
