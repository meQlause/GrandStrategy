using System;

namespace GS.Research
{
    public sealed class VariantRules
    {
        public VariantRules(double traditionStep, double maxTraditionBonus, double stealDegrade)
        {
            TraditionStep = traditionStep;
            MaxTraditionBonus = maxTraditionBonus;
            StealDegrade = stealDegrade;
        }

        public static VariantRules None { get; } = new VariantRules(0.0, 0.0, 1.0);

        public double TraditionStep { get; }

        public double MaxTraditionBonus { get; }

        public double StealDegrade { get; }

        public bool IsActive => TraditionStep > 0.0 && MaxTraditionBonus > 0.0;

        public double TraditionFactor(int priorCount)
        {
            if (!IsActive || priorCount <= 0)
            {
                return 1.0;
            }

            return 1.0 + Math.Min(MaxTraditionBonus, priorCount * TraditionStep);
        }
    }
}
