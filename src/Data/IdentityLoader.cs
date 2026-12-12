using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class IdentityLoader
    {
        private static readonly HashSet<string> EffectIds = new HashSet<string>
        {
            IdentityKeys.Stability,
            IdentityKeys.Bilateral,
            IdentityKeys.Friction,
            IdentityKeys.Trade,
            IdentityKeys.Migration,
            IdentityKeys.Integration,
            IdentityKeys.Occupation,
            IdentityKeys.Separatism,
            IdentityKeys.Ethics,
            IdentityKeys.KinWarCostDiscount,
        };

        public static IdentityRules Load(JToken? root)
        {
            if (root == null)
            {
                return IdentityRules.None;
            }

            Dictionary<string, double> effects = ContentCheck.Amounts(root, "effects", EffectIds, false);
            if (effects.Values.Any(value => value > 1.0))
            {
                throw new InvalidDataException("identity effects must be between zero and one");
            }

            double neutral = OptionalRate(root, "neutralAffinity", 0.5);
            double kin = OptionalRate(root, "kinThreshold", 0.6);
            string secular = root.Value<string>("secularReligionId") ?? string.Empty;
            List<EthicsTrigger> triggers = LoadTriggers(root);
            return new IdentityRules(effects).WithThresholds(neutral, kin).WithEthics(secular, triggers);
        }

        private static double OptionalRate(JToken root, string key, double fallback)
        {
            if (root[key] == null)
            {
                return fallback;
            }

            return ContentCheck.Fraction(root, key, "identity");
        }

        private static List<EthicsTrigger> LoadTriggers(JToken root)
        {
            var triggers = new List<EthicsTrigger>();
            foreach (JToken item in ContentCheck.Items(root, "ethicsTriggers"))
            {
                string branch = ContentCheck.Text(item, "branch", "ethicsTrigger");
                int minTier = item.Value<int?>("minTier") ?? 0;
                if (minTier < 1)
                {
                    throw new InvalidDataException("ethicsTrigger needs integer 'minTier' >= 1");
                }

                triggers.Add(new EthicsTrigger(branch, minTier));
            }

            return triggers;
        }
    }
}
