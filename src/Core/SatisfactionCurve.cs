namespace GS.Core
{
    public sealed class SatisfactionCurve
    {
        public SatisfactionCurve(double absoluteWeight, double gain, double standardHalf)
        {
            AbsoluteWeight = absoluteWeight;
            Gain = gain;
            StandardHalf = standardHalf;
        }

        public double AbsoluteWeight { get; }

        public double Gain { get; }

        public double StandardHalf { get; }
    }
}
