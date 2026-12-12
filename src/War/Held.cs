using System.Collections.Generic;

namespace GS.War
{
    internal readonly struct Held
    {
        public Held(string recipeId, IReadOnlyList<string> provinces)
        {
            RecipeId = recipeId;
            Provinces = provinces;
        }

        public string RecipeId { get; }

        public IReadOnlyList<string> Provinces { get; }
    }
}
