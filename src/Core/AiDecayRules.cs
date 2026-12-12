using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class AiDecayRules
    {
        public AiDecayRules(double chipObsolescence, double computeDecay, double computeHalf, double baseResearch)
        {
            ChipObsolescencePerYear = chipObsolescence;
            ComputeDecayPerYear = computeDecay;
            ComputeHalf = computeHalf;
            BaseResearchBoost = baseResearch;
        }

        public static AiDecayRules None { get; } = new AiDecayRules(0.0, 0.0, 1.0, 0.0);

        public double ChipObsolescencePerYear { get; }

        public double ComputeDecayPerYear { get; }

        public double ComputeHalf { get; }

        public double BaseResearchBoost { get; }

        public double MinLaborFactor { get; private set; } = 1.0;

        public IReadOnlyList<string> EconomyTargets { get; private set; } = Array.Empty<string>();

        public AiDecayRules WithAutomation(double minLaborFactor, IReadOnlyList<string> targets)
        {
            return new AiDecayRules(ChipObsolescencePerYear, ComputeDecayPerYear, ComputeHalf, BaseResearchBoost)
            {
                MinLaborFactor = minLaborFactor,
                EconomyTargets = targets,
            };
        }
    }
}
