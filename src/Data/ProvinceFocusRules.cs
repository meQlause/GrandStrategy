using System;
using System.Collections.Generic;
using System.Linq;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using FocusPackages = System.Collections.Generic.IReadOnlyList<GS.Data.ProvinceFocusPackage>;
using RecipeList = System.Collections.Generic.IEnumerable<GS.Core.Recipe>;

namespace GS.Data
{
    public sealed class ProvinceFocusRules
    {
        public ProvinceFocusRules(int years, Amounts recipes, FocusPackages packages, RecipeList allRecipes)
        {
            _ = recipes ?? throw new ArgumentNullException(nameof(recipes));
            _ = packages ?? throw new ArgumentNullException(nameof(packages));
            _ = allRecipes ?? throw new ArgumentNullException(nameof(allRecipes));
            ReviewYears = years;
            Recipes = recipes;
            Packages = packages;
            RecipeIds = recipes.Keys.ToHashSet();
            OutputIds = allRecipes
                .Where(recipe => RecipeIds.Contains(recipe.RecipeId))
                .SelectMany(recipe => recipe.Flows.Outputs.Keys)
                .ToHashSet();
        }

        public int ReviewYears { get; }

        public Amounts Recipes { get; }

        public FocusPackages Packages { get; }

        public IReadOnlyCollection<string> RecipeIds { get; }

        public IReadOnlyCollection<string> OutputIds { get; }

        public ProvinceLifeRules Life { get; internal set; } = null!;
    }
}
