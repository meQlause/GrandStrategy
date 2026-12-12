namespace GS.Core
{
    public sealed class RecipeRun
    {
        public RecipeRun(string recipeId, double rate, string? limitingStockId)
        {
            RecipeId = recipeId;
            Rate = rate;
            LimitingStockId = limitingStockId;
        }

        public string RecipeId { get; }

        public double Rate { get; }

        public string? LimitingStockId { get; }
    }
}
