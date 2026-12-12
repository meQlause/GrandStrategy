using System;
using Milestones = System.Collections.Generic.IReadOnlyList<string>;
using Programs = System.Collections.Generic.IReadOnlyList<GS.Core.AiProgramLevel>;
using Tiers = System.Collections.Generic.IReadOnlyList<GS.Core.AiAutomationTier>;
using UbiLevels = System.Collections.Generic.IReadOnlyList<GS.Core.AiUbiLevel>;

namespace GS.Core
{
    public sealed class AiRules
    {
        private static readonly AiAutomationTier ZeroTier = new AiAutomationTier(0.0, 0.0, 0.0);
        private static readonly AiProgramLevel ZeroProgram = new AiProgramLevel(0.0, 1.0);
        private static readonly AiUbiLevel ZeroUbi = new AiUbiLevel(0.0, 0.0);

        public AiRules(AiStocks stocks, AiDecayRules tuning, Tiers tiers, AiMilitaryRules military)
        {
            Stocks = stocks;
            Tuning = tuning;
            Tiers = tiers;
            Military = military;
        }

        public static AiRules None { get; } =
            new AiRules(AiStocks.None, AiDecayRules.None, Array.Empty<AiAutomationTier>(), AiMilitaryRules.None);

        public AiStocks Stocks { get; }

        public AiDecayRules Tuning { get; }

        public Tiers Tiers { get; }

        public AiMilitaryRules Military { get; }

        public Programs Programs { get; private set; } = Array.Empty<AiProgramLevel>();

        public UbiLevels UbiLevels { get; private set; } = Array.Empty<AiUbiLevel>();

        public Milestones MilestoneTiers { get; private set; } = Array.Empty<string>();

        public bool IsActive => !string.IsNullOrEmpty(Stocks.BranchId);

        public AiRules WithPolicy(Programs programs, UbiLevels ubiLevels, Milestones milestones)
        {
            return new AiRules(Stocks, Tuning, Tiers, Military)
            {
                Programs = programs,
                UbiLevels = ubiLevels,
                MilestoneTiers = milestones,
            };
        }

        public double ComputeFactor(double compute, double workers)
        {
            double perWorker = workers > 0.0 ? Math.Max(0.0, compute) / workers : 0.0;
            return perWorker > 0.0 && Tuning.ComputeHalf > 0.0 ? perWorker / (perWorker + Tuning.ComputeHalf) : 0.0;
        }

        public AiAutomationTier TierAt(int tier)
        {
            if (tier <= 0 || Tiers.Count == 0)
            {
                return ZeroTier;
            }

            return Tiers[Math.Min(tier, Tiers.Count) - 1];
        }

        public double OutputBonus(int tier, double compute, double workers)
        {
            return TierAt(tier).OutputBonus * ComputeFactor(compute, workers);
        }

        public double LaborCut(int tier, double compute, double workers)
        {
            return TierAt(tier).LaborCut * ComputeFactor(compute, workers);
        }

        public double WorkerScale(int tier, double compute, double workers)
        {
            double output = 1.0 + OutputBonus(tier, compute, workers);
            double labor = Math.Max(Tuning.MinLaborFactor, 1.0 - LaborCut(tier, compute, workers));
            return Math.Clamp(labor / output, Tuning.MinLaborFactor / Math.Max(1.0, output), 1.0);
        }

        public double ResearchBonus(int tier, double compute, double workers)
        {
            double boost = tier > 0 ? TierAt(tier).ResearchBoost : Tuning.BaseResearchBoost;
            return boost * ComputeFactor(compute, workers);
        }

        public double ProgramGdpShare(int step) => ProgramAt(step).GdpShare;

        public double ProgramCapacityFactor(int step) => ProgramAt(step).CapacityFactor;

        public double UbiGdpShare(int step) => UbiAt(step).GdpShare;

        public double UbiWorkSecurity(int step) => UbiAt(step).WorkSecurity;

        private AiProgramLevel ProgramAt(int step)
        {
            return Programs.Count == 0 ? ZeroProgram : Programs[Math.Clamp(step, 0, Programs.Count - 1)];
        }

        private AiUbiLevel UbiAt(int step)
        {
            return UbiLevels.Count == 0 ? ZeroUbi : UbiLevels[Math.Clamp(step, 0, UbiLevels.Count - 1)];
        }
    }
}
