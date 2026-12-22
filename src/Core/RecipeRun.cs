namespace GS.Core
{
    public sealed class RecipeRun
    {
        public RecipeRun(string recipeId, double rate, string? limitingStockId, double requested = -1.0)
        {
            RecipeId = recipeId;
            Rate = rate;
            LimitingStockId = limitingStockId;
            Requested = requested < 0.0 ? rate : requested;
            Baseline = Requested;
        }

        private RecipeRun(RecipeRun source, double baseline)
        {
            RecipeId = source.RecipeId;
            Rate = source.Rate;
            LimitingStockId = source.LimitingStockId;
            Requested = source.Requested;
            Baseline = baseline;
        }

        public string RecipeId { get; }

        public double Rate { get; }

        public string? LimitingStockId { get; }

        public double Requested { get; }

        public double Baseline { get; }

        public RecipeRun WithBaseline(double baseline) => new RecipeRun(this, baseline);
    }
}
