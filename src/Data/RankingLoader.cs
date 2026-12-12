using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using IdSet = System.Collections.Generic.ISet<string>;

namespace GS.Data
{
    internal static class RankingLoader
    {
        private const string Owner = "rankings";

        public static RankingRules? Load(JToken? root, IdSet stockIds)
        {
            if (root == null)
            {
                return null;
            }

            Dictionary<string, double> weights = ReadWeights(root);
            Dictionary<string, double> references = ReadReferences(root);
            List<PowerTier> tiers = ReadTiers(root);
            DominanceRules dominance = ReadDominance(root, stockIds);
            return new RankingRules(weights, tiers, dominance, references);
        }

        private static Dictionary<string, double> ReadReferences(JToken root)
        {
            if (root["categoryReference"] == null)
            {
                return new Dictionary<string, double>();
            }

            var known = new HashSet<string>(RankingKeys.Categories);
            Dictionary<string, double> references = ContentCheck.Amounts(root, "categoryReference", known, false);
            if (references.Values.Any(value => value <= 0.0))
            {
                throw new InvalidDataException(Owner + " category references must be positive");
            }

            return references;
        }

        private static Dictionary<string, double> ReadWeights(JToken root)
        {
            var known = new HashSet<string>(RankingKeys.Categories);
            Dictionary<string, double> weights = ContentCheck.Amounts(root, "weights", known, false);
            string? missing = RankingKeys.Categories.FirstOrDefault(key => !weights.ContainsKey(key));
            if (missing != null)
            {
                throw new InvalidDataException(Owner + " missing weight '" + missing + "'");
            }

            if (weights.Values.Sum() <= 0.0)
            {
                throw new InvalidDataException(Owner + " weights sum must be positive");
            }

            return weights;
        }

        private static List<PowerTier> ReadTiers(JToken root)
        {
            var tiers = new List<PowerTier>();
            foreach (JToken item in ContentCheck.Items(root, "tiers"))
            {
                string name = ContentCheck.Text(item, "name", Owner);
                double minScore = ContentCheck.Fraction(item, "minScore", name);
                double minShare = ContentCheck.Rate(item, "minShare", name);
                tiers.Add(new PowerTier(name, minScore, minShare));
            }

            if (tiers.Count == 0)
            {
                throw new InvalidDataException(Owner + " needs at least one tier");
            }

            for (int index = 1; index < tiers.Count; index++)
            {
                if (tiers[index].MinScore > tiers[index - 1].MinScore)
                {
                    throw new InvalidDataException(Owner + " tiers must be ordered from highest minScore to lowest");
                }
            }

            return tiers;
        }

        private static DominanceRules ReadDominance(JToken root, IdSet stockIds)
        {
            JToken section = root["dominance"] ?? throw new InvalidDataException(Owner + " needs 'dominance'");
            double minLead = ContentCheck.Fraction(section, "minLead", Owner);
            int minYears = ContentCheck.Count(section, "minYears", Owner);
            string reputation = ContentCheck.Text(section, "reputationStock", Owner);
            ContentCheck.Known(stockIds, reputation, Owner);
            double half = ContentCheck.Positive(section, "reputationHalf", Owner);
            double repWeight = ContentCheck.Rate(section, "reputationWeight", Owner);
            double relWeight = ContentCheck.Rate(section, "relationWeight", Owner);
            var influence = new DominanceInfluence(reputation, half, repWeight, relWeight);
            Dictionary<string, double> military = ContentCheck.Amounts(section, "militaryWeights", stockIds, false);
            return new DominanceRules(minLead, minYears, influence, military);
        }
    }
}
