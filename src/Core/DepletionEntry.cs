namespace GS.Core
{
    public sealed class DepletionEntry
    {
        public DepletionEntry(string recipeId, double initialPerCapacity, double minFactor, double power)
        {
            RecipeId = recipeId;
            InitialPerCapacity = initialPerCapacity;
            MinFactor = minFactor;
            Power = power;
        }

        public string RecipeId { get; }

        public double InitialPerCapacity { get; }

        public double MinFactor { get; }

        public double Power { get; }
    }
}
