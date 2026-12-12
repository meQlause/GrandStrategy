namespace GS.Core
{
    public sealed class SocietyTuning
    {
        public SocietyTuning(double adaptationRate, double standardRate, double stabilityRate, SatisfactionCurve curve)
        {
            AdaptationRate = adaptationRate;
            StandardRate = standardRate;
            StabilityRate = stabilityRate;
            Curve = curve;
        }

        public double AdaptationRate { get; }

        public double StandardRate { get; }

        public double StabilityRate { get; }

        public SatisfactionCurve Curve { get; }
    }
}
