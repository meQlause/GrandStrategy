using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Research;
using Branch = GS.Research.ResearchBranch;
using State = GS.Research.ResearchState;

namespace GS.Sim
{
    internal static class ResearchVariantChooser
    {
        public static bool Choose(ResearchBranch branch, ResearchState state, int tier, string direction)
        {
            if (!branch.Directions.Any(item => item.Name == direction))
            {
                return false;
            }

            state.Choose(branch.BranchId, tier, direction);
            return true;
        }

        public static bool Steal(ResearchCatalog catalog, ResearchState thief, ResearchState target, double fraction)
        {
            bool changed = false;
            foreach (ResearchBranch branch in catalog.Branches)
            {
                double diff = Math.Max(0.0, target.Knowledge(branch.BranchId) - thief.Knowledge(branch.BranchId));
                double gain = diff * fraction;
                if (gain > 0.0)
                {
                    int previous = branch.Tier(thief);
                    thief.AddKnowledge(branch.BranchId, gain);
                    branch.Unlock(thief);
                    CopyStolenVariants(branch, thief, target, previous);
                    changed = true;
                }
            }

            return changed;
        }

        public static void ChooseMissing(ResearchState state, ResearchCatalog catalog, double direction, bool heavyBias)
        {
            double bias = (direction * 0.3) + (heavyBias ? 0.25 : 0.0);
            foreach (ResearchBranch branch in catalog.Branches.Where(item => item.Directions.Count > 1))
            {
                FillBranch(state, branch, bias);
            }
        }

        private static void FillBranch(ResearchState state, ResearchBranch branch, double bias)
        {
            int unlocked = branch.Tier(state);
            for (int tier = 1; tier <= unlocked; tier++)
            {
                if (!state.HasChoice(branch.BranchId, tier))
                {
                    state.Choose(branch.BranchId, tier, PickDirection(state, branch, tier, bias));
                }
            }
        }

        private static void CopyStolenVariants(Branch branch, State thief, State source, int pre)
        {
            int unlocked = branch.Tier(thief);
            if (unlocked <= pre)
            {
                return;
            }

            IReadOnlyDictionary<int, string> sourceChoices = source.Choices(branch.BranchId);
            double degrade = branch.Variants.StealDegrade;
            for (int tier = pre + 1; tier <= unlocked; tier++)
            {
                if (sourceChoices.TryGetValue(tier, out string? direction) && !thief.HasChoice(branch.BranchId, tier))
                {
                    thief.Choose(branch.BranchId, tier, direction);
                }

                if (degrade > 0.0 && degrade < 1.0)
                {
                    thief.Degrade(branch.BranchId, tier, degrade);
                }
            }
        }

        private static string PickDirection(ResearchState state, ResearchBranch branch, int tier, double heavyBias)
        {
            SeededRandom stream = state.StreamFor(branch.BranchId, tier);
            string bestName = branch.Directions[0].Name;
            double bestScore = double.NegativeInfinity;
            for (int index = 0; index < branch.Directions.Count; index++)
            {
                DirectionDefinition option = branch.Directions[index];
                double tradition = state.TraditionCount(branch.BranchId, tier, option.Name) * 0.35;
                double score = tradition + StyleAffinity(option, heavyBias) + stream.NextRange(0.0, 0.35);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestName = option.Name;
                }
            }

            return bestName;
        }

        private static double StyleAffinity(DirectionDefinition option, double heavyBias)
        {
            double heavy = option.Weights.GetValueOrDefault("daya") + option.Weights.GetValueOrDefault("kargo");
            double agile =
                option.Weights.GetValueOrDefault("kecepatan") + option.Weights.GetValueOrDefault("efisiensi");
            double safe =
                option.Weights.GetValueOrDefault("keselamatan") + option.Weights.GetValueOrDefault("keamanan");
            return (heavy * heavyBias) + (agile * 0.15) + (safe * Math.Max(0.0, 0.45 - heavyBias));
        }
    }
}
