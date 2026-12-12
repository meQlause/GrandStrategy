using System.Collections.Generic;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class DamageLoader
    {
        public static List<DamageKind> Load(JToken root, ISet<string> stockIds, ISet<string> recipeIds)
        {
            var kinds = new List<DamageKind>();
            var seen = new HashSet<string>();
            var targets = new HashSet<string>(recipeIds) { MilitaryKeys.SupplyAccess, SocietyKeys.LivingStandard };
            foreach (JToken item in ContentCheck.Items(root, "provinceDamage"))
            {
                string id = ContentCheck.Text(item, "id", "province damage");
                ContentCheck.Unique(seen, id, "province damage");
                var rates = Rates(item, id);
                var impacts = ContentCheck.Amounts(item, "impacts", targets, true);
                kinds.Add(new DamageKind(Reconstruction(item, id, stockIds), rates, impacts));
            }

            return kinds;
        }

        private static DamageRates Rates(JToken item, string id)
        {
            double capture = ContentCheck.Fraction(item, "capture", id);
            double repair = ContentCheck.Fraction(item, "repair", id);
            return new DamageRates(capture, repair, ContentCheck.Fraction(item, "decay", id));
        }

        private static Recipe Reconstruction(JToken item, string id, ISet<string> stockIds)
        {
            var inputs = ContentCheck.Amounts(item, "inputs", stockIds, true);
            var workers = ContentCheck.Amounts(item, "requires", stockIds, true);
            var flows = new RecipeFlows(inputs, new Dictionary<string, double>(), workers);
            return new Recipe(id, TickTier.Monthly, flows, 0);
        }
    }
}
