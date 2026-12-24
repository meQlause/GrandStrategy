using System;

namespace GS.Sim
{
    public sealed class FrontReading
    {
        internal FrontReading(FrontForce sideA, FrontForce sideB, int startYear)
        {
            SideA = sideA;
            SideB = sideB;
            StartYear = startYear;
        }

        public FrontForce SideA { get; }

        public FrontForce SideB { get; }

        public int StartYear { get; }

        public bool IsSea { get; internal set; }

        public double Balance { get; internal set; }

        public double CaptureAt { get; internal set; }

        public double Progress => CaptureAt > 0.0 ? Math.Max(-1.0, Math.Min(1.0, Balance / CaptureAt)) : 0.0;
    }
}
