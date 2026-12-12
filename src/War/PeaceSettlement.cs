using GS.Core;

namespace GS.War
{
    public sealed class PeaceSettlement
    {
        public PeaceSettlement(string sideA, string sideB, PeaceTerms terms, OccupationRules rules)
        {
            SideA = sideA;
            SideB = sideB;
            Terms = terms;
            Rules = rules;
        }

        public string SideA { get; }

        public string SideB { get; }

        public PeaceTerms Terms { get; }

        public OccupationRules Rules { get; }
    }
}
