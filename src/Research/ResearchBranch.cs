using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Research
{
    public sealed class ResearchBranch
    {
        public ResearchBranch(string id, IReadOnlyList<TierDefinition> tiers, IReadOnlyList<DirectionDefinition> styles)
        {
            BranchId = id;
            Tiers = tiers;
            Directions = styles;
        }

        public string BranchId { get; }

        public IReadOnlyList<TierDefinition> Tiers { get; }

        public IReadOnlyList<DirectionDefinition> Directions { get; }

        public VariantRules Variants { get; private set; } = VariantRules.None;

        public ResearchBranch WithVariants(VariantRules variants)
        {
            return new ResearchBranch(BranchId, Tiers, Directions) { Variants = variants ?? VariantRules.None };
        }

        public int Tier(ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            double knowledge = checkedState.Knowledge(BranchId);
            int unlocked = 0;
            for (int index = 0; index < Tiers.Count; index++)
            {
                if (Tiers[index].Threshold <= knowledge)
                {
                    unlocked++;
                }
            }

            return unlocked;
        }

        public double Progress(ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            double knowledge = checkedState.Knowledge(BranchId);
            double previous = 0.0;
            double completed = 0.0;
            foreach (double threshold in Tiers.Select(tier => tier.Threshold))
            {
                double span = threshold - previous;
                completed += Math.Min(1.0, Math.Max(0.0, (knowledge - previous) / span));
                previous = threshold;
            }

            return Tiers.Count > 0 ? completed / Tiers.Count : 0.0;
        }

        public double Attribute(string axis, ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            if (checkedState.TryMerged(BranchId, axis, out double cached))
            {
                return cached;
            }

            double total = ComputeAttribute(axis, checkedState);
            checkedState.StoreMerged(BranchId, axis, total);
            return total;
        }

        public double ReadAttribute(string axis, ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            return checkedState.TryMerged(BranchId, axis, out double cached)
                ? cached
                : ComputeAttribute(axis, checkedState);
        }

        public void Unlock(ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            int unlocked = Tier(checkedState);
            for (int tier = 1; tier <= unlocked; tier++)
            {
                if (!checkedState.HasRealised(BranchId, tier))
                {
                    var stream = checkedState.StreamFor(BranchId, tier);
                    checkedState.SetRealised(BranchId, tier, Draw(Tiers[tier - 1], stream));
                }
            }
        }

        private static Dictionary<string, double> Draw(TierDefinition tier, SeededRandom stream)
        {
            var gains = new Dictionary<string, double>();
            foreach (string axis in tier.Gains.Keys.OrderBy(name => name, StringComparer.Ordinal))
            {
                gains[axis] = stream.NextRange(tier.Gains[axis].Min, tier.Gains[axis].Max);
            }

            return gains;
        }

        private double Weight(string axis, string? chosenName)
        {
            DirectionDefinition? direction = null;
            for (int index = 0; index < Directions.Count; index++)
            {
                if (Directions[index].Name == chosenName)
                {
                    direction = Directions[index];
                    break;
                }
            }

            if (direction == null && Directions.Count > 0)
            {
                direction = Directions[0];
            }

            return direction != null && direction.Weights.TryGetValue(axis, out double weight) ? weight : 1.0;
        }

        private double ComputeAttribute(string axis, ResearchState state)
        {
            IReadOnlyDictionary<int, string> chosen = state.Choices(BranchId);
            double total = 0.0;
            int unlocked = Tier(state);
            for (int index = 0; index < unlocked; index++)
            {
                int tier = index + 1;
                string? name = chosen.GetValueOrDefault(tier);
                double gain = state.Realised(BranchId, tier, axis);
                double tradition =
                    name == null ? 1.0 : Variants.TraditionFactor(state.TraditionCount(BranchId, tier, name));
                total += gain * Weight(axis, name) * tradition;
            }

            return total;
        }
    }
}
