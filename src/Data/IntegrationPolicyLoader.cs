using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using Policies = System.Collections.Generic.Dictionary<string, GS.Data.IntegrationPolicyRule>;

namespace GS.Data
{
    internal static class IntegrationPolicyLoader
    {
        private const string Owner = "integrationPolicies";

        public static Policies Load(JToken? section, List<string> order)
        {
            var policies = new Policies();
            if (section == null)
            {
                policies[IntegrationPolicyRule.Default.PolicyId] = IntegrationPolicyRule.Default;
                order.Add(IntegrationPolicyRule.Default.PolicyId);
                return policies;
            }

            var seen = new HashSet<string>();
            foreach (JToken item in section.Children())
            {
                IntegrationPolicyRule rule = ReadPolicy(item);
                ContentCheck.Unique(seen, rule.PolicyId, Owner);
                policies[rule.PolicyId] = rule;
                order.Add(rule.PolicyId);
            }

            if (!policies.ContainsKey(IntegrationPolicyRule.Default.PolicyId))
            {
                throw new InvalidDataException(Owner + " needs default 'standar' policy");
            }

            return policies;
        }

        private static IntegrationPolicyRule ReadPolicy(JToken item)
        {
            string id = ContentCheck.Text(item, "id", Owner);
            return new IntegrationPolicyRule
            {
                PolicyId = id,
                CapitalCost = NonNegative(item, "capitalCost", id),
                CapitalUpkeep = NonNegative(item, "capitalUpkeep", id),
                OutputFactor = ContentCheck.Fraction(item, "outputFactor", id),
                RateScale = NonNegative(item, "rateScale", id),
                DecayScale = NonNegative(item, "decayScale", id),
                SecessionBonus = ContentCheck.Rate(item, "secessionBonus", id),
                IntegrationRate = ContentCheck.Rate(item, "integrationRate", id),
                GarrisonScale = NonNegative(item, "garrisonScale", id),
                MoneyCost = NonNegative(item, "moneyCost", id),
                ReputationDrain = NonNegative(item, "reputationDrain", id),
            };
        }

        private static double NonNegative(JToken item, string key, string owner)
        {
            double value = item.Value<double?>(key) ?? 0.0;
            if (value < 0.0 || !double.IsFinite(value))
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }
    }
}
