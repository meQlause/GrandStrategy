using System;
using GS.Data;
using GS.Economy;

namespace GS.Sim
{
    internal static class ArrearsRule
    {
        public static double Next(double arrears, PayStress stress, ArrearsRules rules)
        {
            double broken = Math.Max(0.0, stress.BrokenShare - rules.Tolerance);
            double wanted = (broken * rules.BrokenWeight) + (stress.UnpaidShare * rules.UnpaidWeight);
            double gain = Math.Min(rules.MaxGain, wanted);
            double strain = rules.Leak > 0.0 ? Math.Min(1.0, gain / rules.Leak) : 1.0;
            double rate = rules.Recovery - ((rules.Recovery - rules.Leak) * strain);
            return Math.Clamp(arrears + gain - (arrears * rate), 0.0, 1.0);
        }
    }
}
