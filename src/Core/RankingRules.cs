using System.Collections.Generic;
using System.Linq;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Tiers = System.Collections.Generic.IReadOnlyList<GS.Core.PowerTier>;

namespace GS.Core
{
    public sealed class RankingRules
    {
        public RankingRules(Amounts weights, Tiers tiers, DominanceRules dominance, Amounts? categoryReference = null)
        {
            Weights = weights;
            Tiers = tiers;
            Dominance = dominance;
            CategoryReference = categoryReference ?? new Dictionary<string, double>();
        }

        public Amounts Weights { get; }

        public Tiers Tiers { get; }

        public DominanceRules Dominance { get; }

        public Amounts CategoryReference { get; }

        public string SuperpowerTier => Tiers[0].Name;

        public string Classify(double score, double share)
        {
            PowerTier? match = Tiers.FirstOrDefault(tier => score >= tier.MinScore && share >= tier.MinShare);
            return match != null ? match.Name : Tiers[Tiers.Count - 1].Name;
        }
    }
}
