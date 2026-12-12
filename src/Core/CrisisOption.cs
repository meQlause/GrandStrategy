namespace GS.Core
{
    public sealed class CrisisOption
    {
        public CrisisOption(string id, DebtRelief? relief, double budgetFactor, double cost)
        {
            OptionId = id;
            Relief = relief;
            BudgetFactor = budgetFactor;
            Cost = cost;
        }

        public string OptionId { get; }

        public DebtRelief? Relief { get; }

        public double BudgetFactor { get; }

        public double Cost { get; }
    }
}
