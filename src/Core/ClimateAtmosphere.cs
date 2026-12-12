using System;

namespace GS.Core
{
    public sealed class ClimateAtmosphere
    {
        private const double PpmUnit = 100.0;

        public ClimateAtmosphere(double initialCo2, double baselineCo2, double naturalSink)
        {
            InitialCo2 = initialCo2;
            BaselineCo2 = baselineCo2;
            NaturalSink = naturalSink;
        }

        public static ClimateAtmosphere None { get; } = new ClimateAtmosphere(0.0, 0.0, 0.0);

        public double InitialCo2 { get; }

        public double BaselineCo2 { get; }

        public double NaturalSink { get; }

        public double WarmingPerCo2 { get; private set; }

        public double WarmingScalePpm { get; private set; }

        public ClimateAtmosphere WithWarming(double perCo2, double scalePpm)
        {
            return new ClimateAtmosphere(InitialCo2, BaselineCo2, NaturalSink)
            {
                WarmingPerCo2 = perCo2,
                WarmingScalePpm = scalePpm,
            };
        }

        public double NextCo2(double currentCo2, double emissions)
        {
            double sink = Math.Max(0.0, currentCo2 - BaselineCo2) * NaturalSink;
            return Math.Max(0.0, currentCo2 + emissions - sink);
        }

        public double TargetTemperature(double co2)
        {
            double excess = Math.Max(0.0, co2 - BaselineCo2);
            double effective =
                WarmingScalePpm > 0.0 ? WarmingScalePpm * Math.Log(1.0 + (excess / WarmingScalePpm)) : excess;
            return WarmingPerCo2 * (effective / PpmUnit);
        }
    }
}
