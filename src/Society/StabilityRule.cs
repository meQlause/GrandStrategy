using System.Collections.Generic;

namespace GS.Society
{
    internal static class StabilityRule
    {
        public static double Target(IReadOnlyDictionary<string, double> power, IReadOnlyDictionary<string, double> sat)
        {
            double sum = 0.0;
            foreach (KeyValuePair<string, double> weight in power)
            {
                sum += weight.Value * sat[weight.Key];
            }

            return sum;
        }

        public static double Smooth(double current, double target, double rate)
        {
            return current + (rate * (target - current));
        }

        public static int NextExtremeYears(int years, double stability, double threshold)
        {
            return stability < threshold ? years + 1 : 0;
        }
    }
}
