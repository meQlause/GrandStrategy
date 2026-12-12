using System;
using System.Collections.Generic;

namespace GS.Research
{
    public sealed class ResearchTuning
    {
        public ResearchTuning(PeopleRates people, MoneyRates money, double catchUp, IReadOnlyList<BudgetLevel> levels)
        {
            People = people;
            Money = money;
            CatchUp = catchUp;
            Levels = levels;
        }

        public PeopleRates People { get; }

        public MoneyRates Money { get; }

        public double CatchUp { get; }

        public IReadOnlyList<BudgetLevel> Levels { get; }

        public BrainDrainRules BrainDrain { get; private set; } = BrainDrainRules.None;

        public VariantRules Variants { get; private set; } = VariantRules.None;

        public ResearchTuning WithBrainDrain(BrainDrainRules brainDrain)
        {
            return new ResearchTuning(People, Money, CatchUp, Levels)
            {
                BrainDrain = brainDrain ?? BrainDrainRules.None,
                Variants = Variants,
            };
        }

        public ResearchTuning WithVariants(VariantRules variants)
        {
            return new ResearchTuning(People, Money, CatchUp, Levels)
            {
                BrainDrain = BrainDrain,
                Variants = variants ?? VariantRules.None,
            };
        }

        public double Researchers(ResearchInput input)
        {
            ResearchInput checkedInput = input ?? throw new ArgumentNullException(nameof(input));
            double baseline = checkedInput.Educated * People.ResearcherShare;
            double pay = Saturate(PerHead(checkedInput.Money, baseline) / People.PayScale);
            return Math.Max(0.0, (baseline * (1.0 + (People.MaxPull * pay))) + checkedInput.Abroad);
        }

        public double Knowledge(ResearchInput input)
        {
            ResearchInput checkedInput = input ?? throw new ArgumentNullException(nameof(input));
            double staff = Researchers(checkedInput);
            double funding = Saturate(PerHead(checkedInput.Money, staff) / Money.Scale);
            double boost = 1.0 + Math.Max(0.0, checkedInput.ComputeBoost);
            return staff * (1.0 + (Money.Boost * funding)) * boost * checkedInput.PeriodShare;
        }

        public double Budget(int level, double gdp)
        {
            return Levels[Math.Min(Math.Max(0, level), Levels.Count - 1)].GdpShare * gdp;
        }

        private static double PerHead(double money, double heads)
        {
            return heads > 0.0 ? money / heads : 0.0;
        }

        private static double Saturate(double ratio)
        {
            return ratio / (ratio + 1.0);
        }
    }
}
