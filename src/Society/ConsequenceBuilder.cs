using System.Collections.Generic;
using GS.Core;

namespace GS.Society
{
    internal static class ConsequenceBuilder
    {
        private const string SourcePrefix = "society-";

        public static List<Modifier> Build(ConsequenceRules rules, IReadOnlyDictionary<string, double> metrics)
        {
            var modifiers = new List<Modifier>();
            foreach (ProductivityRule rule in rules.Productivity)
            {
                double multiplier = rule.Multiplier(metrics[rule.Metric]);
                foreach (string target in rule.Targets)
                {
                    modifiers.Add(new Modifier(SourcePrefix + rule.Metric, target, multiplier, 0.0));
                }
            }

            return modifiers;
        }

        public static double EmigrationRate(ConsequenceRules rules, IReadOnlyDictionary<string, double> metrics)
        {
            return rules.Emigration.Rate(metrics[rules.Emigration.Metric]);
        }

        public static double Rate(EmigrationRule rule, IReadOnlyDictionary<string, double> metrics)
        {
            return rule.Rate(metrics[rule.Metric]);
        }
    }
}
