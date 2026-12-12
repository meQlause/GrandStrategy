using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Budget = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Economy
{
    internal static class BudgetRule
    {
        public static Budget Allocate(double output, Amounts sliders, SpendingPlan spending, double limit)
        {
            double basis = Math.Max(0.0, output);
            var allocated = new Budget(spending.Categories.Count);
            double total = 0.0;
            for (int index = 0; index < spending.Categories.Count; index++)
            {
                SpendingCategory category = spending.Categories[index];
                double amount = basis * Share(sliders, category);
                allocated[category.CategoryId] = amount;
                total += amount;
            }

            if (total > limit && total > 0.0)
            {
                double scale = Math.Max(0.0, limit) / total;
                for (int index = 0; index < spending.Categories.Count; index++)
                {
                    allocated[spending.Categories[index].CategoryId] *= scale;
                }
            }

            return allocated;
        }

        public static Dictionary<string, double> Plan(double output, Amounts sliders, SpendingPlan spending)
        {
            double basis = Math.Max(0.0, output);
            return spending.Categories.ToDictionary(item => item.CategoryId, item => basis * Share(sliders, item));
        }

        public static Dictionary<string, double> Cap(Dictionary<string, double> plan, double limit)
        {
            double total = plan.Values.Sum();
            double scale = total > limit && total > 0.0 ? Math.Max(0.0, limit) / total : 1.0;
            return plan.ToDictionary(item => item.Key, item => item.Value * scale);
        }

        private static double Share(Amounts sliders, SpendingCategory category)
        {
            return sliders.TryGetValue(category.CategoryId, out double share) ? share : 0.0;
        }
    }
}
