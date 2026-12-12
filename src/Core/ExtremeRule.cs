namespace GS.Core
{
    public sealed class ExtremeRule
    {
        public ExtremeRule(double threshold, int years)
        {
            Threshold = threshold;
            Years = years;
        }

        public double Threshold { get; }

        public int Years { get; }
    }
}
