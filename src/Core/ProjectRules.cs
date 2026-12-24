namespace GS.Core
{
    public sealed class ProjectRules
    {
        public ProjectRules(string stockId, double yield, string investmentRecipe, double elasticity)
        {
            StockId = stockId;
            Yield = yield;
            InvestmentRecipe = investmentRecipe;
            Elasticity = elasticity;
        }

        public static ProjectRules None { get; } = new ProjectRules(string.Empty, 0.0, string.Empty, 0.0);

        public string StockId { get; }

        public double Yield { get; }

        public string InvestmentRecipe { get; }

        public double Elasticity { get; }
    }
}
