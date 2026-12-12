using System.Collections.Generic;

namespace GS.Research
{
    public sealed class ResearchLinks
    {
        public ResearchLinks(string educated, string money, int level, IReadOnlyList<MilitaryEffect> effects)
        {
            EducatedStock = educated;
            MoneyStock = money;
            BudgetLevel = level;
            Effects = effects;
        }

        public string EducatedStock { get; }

        public string MoneyStock { get; }

        public int BudgetLevel { get; }

        public IReadOnlyList<MilitaryEffect> Effects { get; }
    }
}
