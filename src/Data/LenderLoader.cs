using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class LenderLoader
    {
        public static LenderRules Load(JToken root)
        {
            JToken section = root["lender"] ?? throw new InvalidDataException("finance.json needs 'lender'");
            double decay = ContentCheck.Fraction(section, "penaltyDecay", "lender");
            var rules = new LenderRules(LoadTrust(section), LoadInterest(section), LoadCrisis(section), decay);
            double maxPenalty =
                section["maxPenalty"] == null ? 0.75 : ContentCheck.Positive(section, "maxPenalty", "lender");
            double cleanDecay =
                section["cleanDecay"] == null ? decay : ContentCheck.Rate(section, "cleanDecay", "lender");
            double cleanRatio = CleanRatio(section);
            double stability =
                section["crisisStabilityPenalty"] == null
                    ? 0.0
                    : ContentCheck.Fraction(section, "crisisStabilityPenalty", "lender");
            LenderRules updated = rules
                .WithPenaltyLimits(maxPenalty, cleanDecay, cleanRatio)
                .WithCrisisStabilityPenalty(stability);
            return updated.WithContagion(LoadContagion(section));
        }

        private static ContagionRules LoadContagion(JToken section)
        {
            JToken? node = section["contagion"];
            if (node == null)
            {
                return ContagionRules.None;
            }

            double tradeWeight = ContentCheck.Fraction(node, "tradeWeight", "lender contagion");
            double demandShock = ContentCheck.Fraction(node, "demandShock", "lender contagion");
            double maxPenalty = ContentCheck.Fraction(node, "maxPenalty", "lender contagion");
            string target = node.Value<string>("demandTarget") ?? string.Empty;
            return new ContagionRules(tradeWeight, demandShock, maxPenalty, target);
        }

        private static double CleanRatio(JToken section)
        {
            if (section["cleanDebtRatio"] == null)
            {
                return 0.3;
            }

            double value = ContentCheck.Number(section, "cleanDebtRatio", "lender");
            if (value < 0.0)
            {
                throw new InvalidDataException("lender needs non-negative 'cleanDebtRatio'");
            }

            return value;
        }

        private static JToken Part(JToken section, string key)
        {
            return section[key] ?? throw new InvalidDataException("lender needs '" + key + "'");
        }

        private static TrustFormula LoadTrust(JToken section)
        {
            JToken trust = Part(section, "trust");
            double debt = ContentCheck.Positive(trust, "debtWeight", "lender trust");
            double stability = ContentCheck.Fraction(trust, "stabilityWeight", "lender trust");
            double reference = ContentCheck.Fraction(trust, "stabilityRef", "lender trust");
            return new TrustFormula(debt, stability, reference, ContentCheck.Fraction(trust, "smoothing", "trust"));
        }

        private static InterestCurve LoadInterest(JToken section)
        {
            JToken interest = Part(section, "interest");
            double baseRate = ContentCheck.Fraction(interest, "baseRate", "lender interest");
            return new InterestCurve(baseRate, ContentCheck.Fraction(interest, "spread", "lender interest"));
        }

        private static CrisisBand LoadCrisis(JToken section)
        {
            JToken crisis = Part(section, "crisis");
            double enter = ContentCheck.Fraction(crisis, "enterBelow", "lender crisis");
            double exit = ContentCheck.Fraction(crisis, "exitAbove", "lender crisis");
            if (exit < enter)
            {
                throw new InvalidDataException("lender crisis needs exitAbove not below enterBelow");
            }

            return new CrisisBand(enter, exit);
        }
    }
}
