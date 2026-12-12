using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class DominanceRules
    {
        public DominanceRules(double minLead, int minYears, DominanceInfluence influence, Amounts militaryWeights)
        {
            MinLead = minLead;
            MinYears = minYears;
            Influence = influence;
            MilitaryWeights = militaryWeights;
        }

        public double MinLead { get; }

        public int MinYears { get; }

        public DominanceInfluence Influence { get; }

        public Amounts MilitaryWeights { get; }
    }
}
