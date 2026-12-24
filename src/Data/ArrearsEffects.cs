using System;

namespace GS.Data
{
    public sealed class ArrearsEffects
    {
        public double From { get; internal set; }

        public double Stability { get; internal set; }

        public double Morale { get; internal set; }

        public double Desertion { get; internal set; }

        public double Separatism { get; internal set; }

        public double Reach(double arrears) => Math.Max(0.0, arrears - From) / (1.0 - From);
    }
}
