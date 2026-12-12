namespace GS.Core
{
    public sealed class Recipe
    {
        public Recipe(string id, TickTier tier, RecipeFlows flows, int priority)
        {
            RecipeId = id;
            Tier = tier;
            Flows = flows;
            Priority = priority;
        }

        public string RecipeId { get; }

        public TickTier Tier { get; }

        public RecipeFlows Flows { get; }

        public int Priority { get; }
    }
}
