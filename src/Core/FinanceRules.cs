namespace GS.Core
{
    public sealed class FinanceRules
    {
        public FinanceRules(MoneyBook money, IncomeRules income, SpendingPlan spending, LenderRules lender)
        {
            Money = money;
            Income = income;
            Spending = spending;
            Lender = lender;
        }

        public MoneyBook Money { get; }

        public IncomeRules Income { get; }

        public SpendingPlan Spending { get; }

        public LenderRules Lender { get; }

        public BureaucracyRules Bureaucracy { get; private set; } = BureaucracyRules.None;

        public ClimateRules Climate { get; private set; } = ClimateRules.None;

        public AiRules AiRules { get; private set; } = AiRules.None;

        public CapitalDiminishingRules CapitalDiminishing { get; private set; } = CapitalDiminishingRules.None;

        public DepletionRules Depletion { get; private set; } = DepletionRules.None;

        public CivilQualityRules CivilQuality { get; private set; } = CivilQualityRules.None;

        public ProgramRules Programs { get; private set; } = ProgramRules.None;

        public FinanceRules WithBureaucracy(BureaucracyRules bureaucracy)
        {
            FinanceRules copy = Copy();
            copy.Bureaucracy = bureaucracy ?? BureaucracyRules.None;
            return copy;
        }

        public FinanceRules WithClimate(ClimateRules climate)
        {
            FinanceRules copy = Copy();
            copy.Climate = climate ?? ClimateRules.None;
            return copy;
        }

        public FinanceRules WithAiRules(AiRules aiRules)
        {
            FinanceRules copy = Copy();
            copy.AiRules = aiRules ?? AiRules.None;
            return copy;
        }

        public FinanceRules WithCapitalDiminishing(CapitalDiminishingRules diminishing)
        {
            FinanceRules copy = Copy();
            copy.CapitalDiminishing = diminishing ?? CapitalDiminishingRules.None;
            return copy;
        }

        public FinanceRules WithDepletion(DepletionRules depletion)
        {
            FinanceRules copy = Copy();
            copy.Depletion = depletion ?? DepletionRules.None;
            return copy;
        }

        public FinanceRules WithCivilQuality(CivilQualityRules civilQuality)
        {
            FinanceRules copy = Copy();
            copy.CivilQuality = civilQuality ?? CivilQualityRules.None;
            return copy;
        }

        public FinanceRules WithPrograms(ProgramRules programs)
        {
            FinanceRules copy = Copy();
            copy.Programs = programs ?? ProgramRules.None;
            return copy;
        }

        private FinanceRules Copy()
        {
            return new FinanceRules(Money, Income, Spending, Lender)
            {
                Bureaucracy = Bureaucracy,
                Climate = Climate,
                AiRules = AiRules,
                CapitalDiminishing = CapitalDiminishing,
                Depletion = Depletion,
                CivilQuality = CivilQuality,
                Programs = Programs,
            };
        }
    }
}
