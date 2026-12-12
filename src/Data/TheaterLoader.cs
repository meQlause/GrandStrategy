using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class TheaterLoader
    {
        public static List<TheaterRule> Load(JToken root, ISet<string> stocks, ISet<string> damageKinds)
        {
            var rules = new List<TheaterRule>();
            foreach (JToken item in ContentCheck.Items(root, "theaters"))
            {
                string stockId = ContentCheck.Text(item, "capacityStock", "theater");
                ContentCheck.Known(stocks, stockId, "theater");
                double cost = ContentCheck.Fraction(item, "cost", "theater");
                double support = ContentCheck.Fraction(item, "support", "theater");
                var damage = ContentCheck.Amounts(item, "damage", damageKinds, true);
                if (damage.Values.Any(fraction => fraction > 1.0))
                {
                    throw new InvalidDataException("theater damage must be a fraction");
                }

                var rule = new TheaterRule(stockId, cost, support, damage);
                rules.Add(WithDefense(item, stocks, rule));
            }

            return rules;
        }

        private static TheaterRule WithDefense(JToken item, ISet<string> stocks, TheaterRule rule)
        {
            string? defenseStock = item.Value<string>("defenseStock");
            if (string.IsNullOrWhiteSpace(defenseStock))
            {
                return rule;
            }

            ContentCheck.Known(stocks, defenseStock, "theater");
            double defenseCost = ContentCheck.Fraction(item, "defenseCost", "theater");
            double intercept = ContentCheck.Number(item, "intercept", "theater");
            if (intercept < 0.0)
            {
                throw new InvalidDataException("theater needs non-negative 'intercept'");
            }

            double attrition = ContentCheck.Fraction(item, "attrition", "theater");
            return rule.WithDefense(new TheaterDefense(defenseStock, defenseCost, intercept, attrition));
        }
    }
}
