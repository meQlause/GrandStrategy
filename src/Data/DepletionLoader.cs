using System.Collections.Generic;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class DepletionLoader
    {
        public static DepletionRules Load(JToken root, FinanceReferences references)
        {
            JToken? section = root["depletion"];
            if (section == null)
            {
                return DepletionRules.None;
            }

            var entries = new List<DepletionEntry>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "reserves"))
            {
                string recipeId = ContentCheck.Text(item, "recipeId", "depletion");
                ContentCheck.Unique(seen, recipeId, "depletion");
                ContentCheck.Known(references.RecipeIds, recipeId, "depletion");
                double initial = ContentCheck.Positive(item, "initialPerCapacity", "depletion '" + recipeId + "'");
                double minFactor = ContentCheck.Fraction(item, "minFactor", "depletion '" + recipeId + "'");
                double power = ContentCheck.Positive(item, "power", "depletion '" + recipeId + "'");
                entries.Add(new DepletionEntry(recipeId, initial, minFactor, power));
            }

            double discovery =
                section["discoveryRate"] == null ? 0.0 : ContentCheck.Fraction(section, "discoveryRate", "depletion");
            double low =
                section["lowThreshold"] == null ? 0.4 : ContentCheck.Fraction(section, "lowThreshold", "depletion");
            return new DepletionRules(entries, discovery, low);
        }
    }
}
