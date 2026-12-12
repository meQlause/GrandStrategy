using System;

namespace GS.Core
{
    public sealed class TrustFormula
    {
        public TrustFormula(double debtWeight, double stabilityWeight, double stabilityRef, double smoothing)
        {
            DebtWeight = debtWeight;
            StabilityWeight = stabilityWeight;
            StabilityRef = stabilityRef;
            Smoothing = smoothing;
        }

        public double DebtWeight { get; }

        public double StabilityWeight { get; }

        public double StabilityRef { get; }

        public double Smoothing { get; }

        public static double InflationTerm(double inflation, double weight)
        {
            return -weight * Math.Max(0.0, inflation);
        }

        public double DebtTerm(double debtToOutput)
        {
            return -DebtWeight * Math.Max(0.0, debtToOutput);
        }

        public double StabilityTerm(double stability)
        {
            return StabilityWeight * (stability - StabilityRef);
        }

        public double Target(double debtToOutput, double stability)
        {
            return Target(debtToOutput, stability, 0.0);
        }

        public double Target(double debtToOutput, double stability, double inflationTerm)
        {
            double raw = 1.0 + DebtTerm(debtToOutput) + StabilityTerm(stability) + inflationTerm;
            return Math.Min(1.0, Math.Max(0.0, raw));
        }

        public double Smooth(double current, double target)
        {
            return current + (Smoothing * (target - current));
        }
    }
}
