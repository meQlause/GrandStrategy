using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    public sealed class ResearchCatalog
    {
        private readonly Dictionary<string, ResearchBranch> _byId;

        public ResearchCatalog(ResearchTuning tuning, IReadOnlyList<ResearchBranch> branches, ResearchLinks links)
        {
            Tuning = tuning;
            Branches = branches;
            Links = links;
            _byId = branches.ToDictionary(branch => branch.BranchId);
        }

        public ResearchTuning Tuning { get; }

        public IReadOnlyList<ResearchBranch> Branches { get; }

        public ResearchLinks Links { get; }

        public TechContent? Tech { get; set; }

        public ResearchBranch? Branch(string branchId)
        {
            return _byId.GetValueOrDefault(branchId);
        }

        public double Power(ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            double total = 1.0;
            foreach (MilitaryEffect effect in Links.Effects)
            {
                ResearchBranch branch = _byId[effect.BranchId];
                total += effect.Scale * branch.Attribute(effect.Axis, checkedState);
            }

            return total;
        }

        public double Progress(ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            if (checkedState.Tech != null)
            {
                return checkedState.Tech.KnownCount / (double)checkedState.Tech.Size;
            }

            double sum = 0.0;
            for (int index = 0; index < Branches.Count; index++)
            {
                sum += Branches[index].Progress(checkedState);
            }

            return Branches.Count > 0 ? sum / Branches.Count : 0.0;
        }

        public double Knowledge(ResearchState state)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            if (checkedState.Tech != null)
            {
                return checkedState.Tech.Total;
            }

            double sum = 0.0;
            for (int index = 0; index < Branches.Count; index++)
            {
                sum += checkedState.Knowledge(Branches[index].BranchId);
            }

            return sum;
        }

        public double Step(ResearchState state, ResearchInput input, IReadOnlyDictionary<string, int> leaders)
        {
            ResearchState checkedState = state ?? throw new ArgumentNullException(nameof(state));
            double total = Tuning.Knowledge(input);
            var weights = new double[Branches.Count];
            double weightSum = SumWeights(checkedState, weights);
            double added = 0.0;
            for (int index = 0; index < Branches.Count; index++)
            {
                ResearchBranch branch = Branches[index];
                double share = weightSum > 0.0 ? weights[index] / weightSum : 0.0;
                double gain = total * share * CatchUp(checkedState, branch, leaders);
                checkedState.AddKnowledge(branch.BranchId, gain);
                branch.Unlock(checkedState);
                added += gain;
            }

            return added;
        }

        public void Inherit(ResearchState state, ResearchState parent, double fraction)
        {
            ResearchState child = state ?? throw new ArgumentNullException(nameof(state));
            ResearchState source = parent ?? throw new ArgumentNullException(nameof(parent));
            foreach (ResearchBranch branch in Branches)
            {
                string branchId = branch.BranchId;
                child.AddKnowledge(branchId, source.Knowledge(branchId) * fraction);
                int tier = branch.Tier(child);
                foreach (KeyValuePair<int, string> choice in source.Choices(branchId))
                {
                    if (choice.Key <= tier)
                    {
                        child.Choose(branchId, choice.Key, choice.Value);
                    }
                }

                branch.Unlock(child);
            }
        }

        private static double Weight(ResearchState state, ResearchBranch branch)
        {
            return state.Focus.Count == 0 ? 1.0 : state.Focus.GetValueOrDefault(branch.BranchId);
        }

        private double SumWeights(ResearchState state, double[] weights)
        {
            double sum = 0.0;
            for (int index = 0; index < Branches.Count; index++)
            {
                double weight = Weight(state, Branches[index]);
                weights[index] = weight;
                sum += weight;
            }

            return sum;
        }

        private double CatchUp(ResearchState state, ResearchBranch branch, IReadOnlyDictionary<string, int> leaders)
        {
            bool isBehind = leaders.GetValueOrDefault(branch.BranchId) > branch.Tier(state);
            return isBehind ? 1.0 + Tuning.CatchUp : 1.0;
        }
    }
}
