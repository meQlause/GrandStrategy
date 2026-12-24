using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;

namespace GS.Data
{
    internal static class PolicyLoader
    {
        public static Dictionary<string, FiscalPolicy> Load(JToken root, FinanceReferences refs, PolicyBasis basis)
        {
            JToken section = root["countries"] ?? throw new InvalidDataException("finance.json needs 'countries'");
            var policies = new Dictionary<string, FiscalPolicy>();
            foreach (JProperty item in section.Children<JProperty>())
            {
                ContentCheck.Known(refs.CountryIds, item.Name, "finance country");
                policies[item.Name] = LoadPolicy(item.Value, item.Name, refs, basis);
            }

            string? missing = refs.CountryIds.FirstOrDefault(id => !policies.ContainsKey(id));
            if (missing != null)
            {
                throw new InvalidDataException("finance.json lacks a policy for country '" + missing + "'");
            }

            return policies;
        }

        private static FiscalPolicy LoadPolicy(JToken item, string id, FinanceReferences refs, PolicyBasis basis)
        {
            string owner = "fiscal policy of '" + id + "'";
            JToken taxes = item["taxes"] ?? throw new InvalidDataException(owner + " needs 'taxes'");
            Ranges ranges = basis.Ranges;
            var corporate = ContentCheck.Amounts(taxes, "corporate", refs.RecipeIds, false);
            double informal = ContentCheck.Fraction(item, "informal", owner);
            double debt = ContentCheck.Number(item, "debt", owner);
            if (debt < 0.0)
            {
                throw new InvalidDataException(owner + " needs a non-negative 'debt'");
            }

            var steps = TradeStanceLoader.Load(item, refs, id, ranges);
            steps[FiscalPolicy.IncomeTax] = Pick(taxes, "income", ranges, FiscalPolicy.IncomeTax);
            steps[FiscalPolicy.ConsumptionTax] = Pick(taxes, "consumption", ranges, FiscalPolicy.ConsumptionTax);
            MilitaryStanceLoader.Fill(steps, item, ranges);
            FillOptional(steps, item, ranges);
            FillPrograms(steps, item, ranges);
            foreach (KeyValuePair<string, int> budget in Budget(item, basis))
            {
                steps[budget.Key] = budget.Value;
            }

            return new FiscalPolicy(new PolicyLevels(ranges, steps), corporate, informal, debt);
        }

        private static void FillOptional(Dictionary<string, int> steps, JToken item, Ranges ranges)
        {
            (string Key, string Target)[] pairs =
            {
                ("research", ResearchKeys.Budget),
                ("bureaucracy", GovernanceKeys.Bureaucracy),
                ("carbonTax", ClimateKeys.CarbonTax),
                ("aiProgram", AiKeys.ProgramLever),
                ("ubi", AiKeys.UbiLever),
            };
            foreach ((string key, string target) in pairs)
            {
                if (ranges.ContainsKey(target))
                {
                    steps[target] = Pick(item, key, ranges, target);
                }
            }

            (string Key, string Target)[] defaults =
            {
                ("civilLiberty", GovernanceKeys.CivilLiberty),
                ("qualityStandard", FinanceKeys.QualityStandard),
                ("corporate_rate", FiscalPolicy.CorporateTax),
            };
            foreach ((string key, string target) in defaults)
            {
                if (ranges.ContainsKey(target))
                {
                    steps[target] =
                        item[key] != null ? Pick(item, key, ranges, target) : ranges[target].Levels.Count / 2;
                }
            }
        }

        private static void FillPrograms(Dictionary<string, int> steps, JToken item, Ranges ranges)
        {
            foreach (KeyValuePair<string, LeverRange> range in ranges.Where(entry => entry.Value.StartName != null))
            {
                JToken? named = item["programs"];
                steps[range.Key] =
                    named?[range.Key] != null
                        ? Pick(named, range.Key, ranges, range.Key)
                        : range.Value.StepOf(range.Value.StartName!);
            }
        }

        private static int Pick(JToken? group, string key, Ranges ranges, string target)
        {
            return LevelChoice.Pick(group, key, ranges, target);
        }

        private static Dictionary<string, int> Budget(JToken item, PolicyBasis basis)
        {
            JToken? group = item["budget"];
            var known = new HashSet<string>(basis.Plan.Categories.Select(category => category.CategoryId));
            foreach (string name in (group?.Children<JProperty>() ?? Enumerable.Empty<JProperty>()).Select(p => p.Name))
            {
                ContentCheck.Known(known, name, "budget");
            }

            var budget = new Dictionary<string, int>();
            foreach (string id in known)
            {
                string target = FiscalPolicy.BudgetPrefix + id;
                budget[target] = Pick(group, id, basis.Ranges, target);
            }

            return budget;
        }
    }
}
