using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class DiplomacyLoader
    {
        private const string Owner = "diplomacy";

        public static DiplomacyRules Load(JToken? root)
        {
            if (root == null)
            {
                return DiplomacyRules.None;
            }

            BilateralRules bilateral = LoadBilateral(RequireSection(root, "bilateral"));
            BalancingRules balancing = LoadBalancing(RequireSection(root, "balancing"));
            OrganizationRules organizations = OrganizationLoader.Load(RequireSection(root, "organizations"));
            EspionageRules espionage = EspionageLoader.Load(RequireSection(root, "espionage"));
            return new DiplomacyRules(bilateral, balancing).WithSystems(organizations, espionage);
        }

        internal static double Relation(JToken section, string key, string owner)
        {
            double value = ContentCheck.Number(section, key, owner);
            if (value < -1.0 || value > 1.0)
            {
                throw new InvalidDataException(owner + " needs '" + key + "' between -1 and 1");
            }

            return value;
        }

        internal static double NonNegative(JToken section, string key, string owner)
        {
            double value = ContentCheck.Number(section, key, owner);
            if (value < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }

        internal static double OptionalNonNegative(JToken section, string key, string owner)
        {
            double value = section.Value<double?>(key) ?? 0.0;
            if (value < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }

        private static JToken RequireSection(JToken root, string key)
        {
            return root[key] ?? throw new InvalidDataException(Owner + " needs '" + key + "'");
        }

        private static BilateralRules LoadBilateral(JToken section)
        {
            int maxAlliances = ContentCheck.Count(section, "maxAlliances", "bilateral");
            int maxTradePacts = ContentCheck.Count(section, "maxTradePacts", "bilateral");
            int cooldown = ContentCheck.Count(section, "actionCooldownYears", "bilateral");
            int expiry = ContentCheck.Count(section, "offerExpiryYears", "bilateral");
            double allyMin = Relation(section, "allianceMinRelation", "bilateral");
            double pactMin = Relation(section, "tradePactMinRelation", "bilateral");
            double proposeAlly = NonNegative(section, "proposeAllianceCost", "bilateral");
            double breakAlly = NonNegative(section, "breakAllianceCost", "bilateral");
            double proposePact = NonNegative(section, "proposeTradePactCost", "bilateral");
            double breakPact = NonNegative(section, "breakTradePactCost", "bilateral");
            double linkDiscount = ContentCheck.Fraction(section, "tradePactLinkDiscount", "bilateral");
            double tariffDiscount = ContentCheck.Fraction(section, "tradePactTariffDiscount", "bilateral");
            double drift = ContentCheck.Fraction(section, "tradePactMonthlyRelationDrift", "bilateral");
            BilateralRules rules = new BilateralRules(maxAlliances, maxTradePacts, cooldown, expiry)
                .WithThresholds(allyMin, pactMin)
                .WithCosts(proposeAlly, breakAlly, proposePact, breakPact)
                .WithTradeEffects(linkDiscount, tariffDiscount, drift);
            return LoadBilateralCombat(section, rules);
        }

        private static BilateralRules LoadBilateralCombat(JToken section, BilateralRules rules)
        {
            double allyCombat = ContentCheck.Rate(section, "allyCombatContribution", "bilateral");
            double allyLoss = ContentCheck.Rate(section, "allyLossShare", "bilateral");
            double allyGain = ContentCheck.Rate(section, "allyWarRelationGain", "bilateral");
            double betrayRel = ContentCheck.Rate(section, "betrayalRelationPenalty", "bilateral");
            double betrayRep = OptionalNonNegative(section, "betrayalReputationPenalty", "bilateral");
            double breakPenalty = ContentCheck.Rate(section, "breakPactRelationPenalty", "bilateral");
            return rules
                .WithWarEffects(allyCombat, allyLoss, allyGain)
                .WithBetrayal(betrayRel, betrayRep, breakPenalty);
        }

        private static BalancingRules LoadBalancing(JToken section)
        {
            double superpowerMin = ContentCheck.Fraction(section, "superpowerMinScore", "balancing");
            double challengerMin = ContentCheck.Fraction(section, "challengerMinScore", "balancing");
            double gap = ContentCheck.Positive(section, "gapThreshold", "balancing");
            if (gap > 1.0)
            {
                throw new InvalidDataException("balancing needs 'gapThreshold' between 0 and 1");
            }

            double penalty = ContentCheck.Fraction(section, "rivalryPenalty", "balancing");
            double threat = NonNegative(section, "threatWeight", "balancing");
            double balance = NonNegative(section, "allianceBalanceWeight", "balancing");
            var balancing = new BalancingRules(superpowerMin, challengerMin, gap, penalty);
            return balancing.WithWeights(threat, balance);
        }
    }
}
