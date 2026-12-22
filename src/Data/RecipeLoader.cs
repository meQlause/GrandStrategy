using System;
using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class RecipeLoader
    {
        public static List<Recipe> Load(JToken root, ISet<string> stockIds)
        {
            var recipes = new List<Recipe>();
            var seen = new HashSet<string>();
            foreach (JToken item in root.Children())
            {
                string id = ContentCheck.Text(item, "id", "recipe");
                ContentCheck.Unique(seen, id, "recipe");
                var inputs = ContentCheck.Amounts(item, "inputs", stockIds, true);
                var outputs = ContentCheck.Amounts(item, "outputs", stockIds, true);
                var needs = ContentCheck.Amounts(item, "requires", stockIds, true);
                var flows = new RecipeFlows(inputs, outputs, needs);
                var recipe = new Recipe(id, ParseTier(item, id), flows, item.Value<int?>("priority") ?? 0);
                recipes.Add(recipe.WithSector(item.Value<string?>("sector") ?? id));
            }

            return recipes;
        }

        private static TickTier ParseTier(JToken item, string id)
        {
            string text = ContentCheck.Text(item, "tier", "recipe '" + id + "'");
            if (Enum.TryParse(text, true, out TickTier tier) && Enum.IsDefined(typeof(TickTier), tier))
            {
                return tier;
            }

            throw new InvalidDataException("recipe '" + id + "' has unknown tier '" + text + "'");
        }
    }
}
