using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class SpendingLoader
    {
        public static SpendingPlan Load(JToken root, FinanceReferences references)
        {
            JToken section = root["spending"] ?? throw new InvalidDataException("finance.json needs 'spending'");
            var categories = new List<SpendingCategory>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "categories"))
            {
                SpendingCategory category = LoadCategory(item, references);
                ContentCheck.Unique(seen, category.CategoryId, "spending category");
                categories.Add(category);
            }

            double months = ContentCheck.Positive(section, "reserveMonths", "spending");
            double notable = ContentCheck.Fraction(section, "notableDeficit", "spending");
            return new SpendingPlan(categories, months, notable).WithPurchases(LoadPurchases(section, references));
        }

        private static PurchaseRules LoadPurchases(JToken spending, FinanceReferences references)
        {
            JToken? section = spending["purchases"];
            if (section == null)
            {
                return PurchaseRules.None;
            }

            string stock = ContentCheck.Text(section, "stock", "purchases");
            ContentCheck.Known(references.StockIds, stock, "purchases");
            return new PurchaseRules(stock, ContentCheck.Fraction(section, "share", "purchases"));
        }

        private static SpendingCategory LoadCategory(JToken item, FinanceReferences references)
        {
            string id = ContentCheck.Text(item, "id", "spending category");
            string owner = "spending category '" + id + "'";
            string? stock = item.Value<string>("stock");
            if (stock == null)
            {
                return new SpendingCategory(id, null, 0.0, null);
            }

            ContentCheck.Known(references.StockIds, stock, owner);
            double perMoney = ContentCheck.Positive(item, "perMoney", owner);
            return new SpendingCategory(id, stock, perMoney, LoadCurve(item, references, owner));
        }

        private static ModifierCurve? LoadCurve(JToken item, FinanceReferences references, string owner)
        {
            JToken? section = item["modifier"];
            if (section == null)
            {
                return null;
            }

            var known = new HashSet<string>(references.RecipeIds) { FinanceKeys.Mortality };
            var targets = new List<string>();
            foreach (JToken target in ContentCheck.Items(section, "targets"))
            {
                string id = target.Value<string>() ?? string.Empty;
                ContentCheck.Known(known, id, owner);
                targets.Add(id);
            }

            double gain = ContentCheck.Number(section, "gain", owner);
            return new ModifierCurve(targets, gain, ContentCheck.Positive(section, "half", owner));
        }
    }
}
