using System;

namespace GS.Research
{
    public sealed class TechCurve
    {
        public TechCurve(double perPoint, double most, double least)
        {
            PerPoint = perPoint;
            Most = most;
            Least = least;
        }

        public double PerPoint { get; }

        public double Most { get; }

        public double Least { get; }

        public double Value(double points)
        {
            double limit = points >= 0.0 ? Most : Least;
            return limit > 0.0
                ? Math.Sign(points) * limit * (1.0 - Math.Exp(-Math.Abs(points) * PerPoint / limit))
                : 0.0;
        }
    }
}
