namespace GS.Core
{
    public sealed class ScarcityRule
    {
        public ScarcityRule(double reference, double exponent, double ceiling)
        {
            Reference = reference;
            Exponent = exponent;
            Ceiling = ceiling;
        }

        public double Reference { get; }

        public double Exponent { get; }

        public double Ceiling { get; }
    }
}
