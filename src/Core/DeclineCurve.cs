using System;

namespace GS.Core
{
    public sealed class DeclineCurve
    {
        public DeclineCurve(double half, double steepness)
        {
            Half = half;
            Steepness = steepness;
        }

        public double Half { get; }

        public double Steepness { get; }

        public double Factor(double level)
        {
            return 1.0 / (1.0 + Math.Pow(Math.Max(0.0, level) / Half, Steepness));
        }
    }
}
