using System;
using System.Collections.Generic;
using Levels = System.Collections.Generic.IReadOnlyList<GS.Core.CarbonTaxLevel>;
using Modifiers = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class CarbonTaxRules
    {
        private static readonly Modifiers EmptyModifiers = new Dictionary<string, double>();
        private static readonly CarbonTaxLevel ZeroLevel = new CarbonTaxLevel(0.0, 0.0, EmptyModifiers);

        public CarbonTaxRules(Levels levels, double baseRiskExposure, double riskWarmingScale)
        {
            Levels = levels ?? throw new ArgumentNullException(nameof(levels));
            BaseRiskExposure = baseRiskExposure;
            RiskWarmingScale = riskWarmingScale;
        }

        public static CarbonTaxRules None { get; } = new CarbonTaxRules(new List<CarbonTaxLevel>(), 0.0, 1.0);

        public bool IsActive => Levels.Count > 0;

        public Levels Levels { get; }

        public double BaseRiskExposure { get; }

        public double RiskWarmingScale { get; }

        public CarbonTaxLevel LevelAt(int step)
        {
            if (!IsActive)
            {
                return ZeroLevel;
            }

            int clamped = Math.Max(0, Math.Min(Levels.Count - 1, step));
            return Levels[clamped];
        }

        public double EmissionCut(int step) => LevelAt(step).EmissionCut;

        public double RevenueRate(int step) => LevelAt(step).RevenueRate;

        public Modifiers Modifiers(int step) => LevelAt(step).Modifiers;
    }
}
