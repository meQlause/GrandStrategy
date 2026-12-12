using System;
using GS.Core;

namespace GS.Trade
{
    public static class PriceMove
    {
        public static double World(WorldPriceRule rule, double current, double origin, double pressure)
        {
            WorldPriceRule checkedRule = rule ?? throw new ArgumentNullException(nameof(rule));
            double target = origin * Math.Exp(checkedRule.Sensitivity * Math.Max(-1.0, Math.Min(1.0, pressure)));
            double bounded = Math.Max(origin * checkedRule.Floor, Math.Min(origin * checkedRule.Ceiling, target));
            return current + (checkedRule.Smoothing * (bounded - current));
        }

        public static double Scarcity(ScarcityRule rule, double cover)
        {
            ScarcityRule checkedRule = rule ?? throw new ArgumentNullException(nameof(rule));
            if (cover >= checkedRule.Reference)
            {
                return 1.0;
            }

            double ratio = checkedRule.Reference / Math.Max(cover, double.Epsilon);
            return Math.Min(checkedRule.Ceiling, Math.Pow(ratio, checkedRule.Exponent));
        }
    }
}
