using System;

namespace GS.Core
{
    public sealed class ClimateBandCurve
    {
        public ClimateBandCurve(double linear, double quadratic)
        {
            Linear = linear;
            Quadratic = quadratic;
        }

        public double Linear { get; }

        public double Quadratic { get; }

        public double Delta(double temperatureDelta)
        {
            double rise = Math.Max(0.0, temperatureDelta);
            return (Linear * rise) + (Quadratic * rise * rise);
        }
    }
}
