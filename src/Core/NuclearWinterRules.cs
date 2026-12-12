namespace GS.Core
{
    public sealed class NuclearWinterRules
    {
        public NuclearWinterRules(string recipeId, double decayPerYear, double maxFarmPenalty, double halfSoot)
        {
            RecipeId = recipeId;
            DecayPerYear = decayPerYear;
            MaxFarmPenalty = maxFarmPenalty;
            HalfSoot = halfSoot;
        }

        public static NuclearWinterRules None { get; } = new NuclearWinterRules(string.Empty, 0.0, 0.0, 1.0);

        public string RecipeId { get; }

        public double DecayPerYear { get; }

        public double MaxFarmPenalty { get; }

        public double HalfSoot { get; }

        public bool IsActive => !string.IsNullOrEmpty(RecipeId);
    }
}
