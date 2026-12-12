using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ModifierCurve
    {
        public ModifierCurve(IReadOnlyList<string> targets, double gain, double half)
        {
            Targets = targets;
            Gain = gain;
            Half = half;
        }

        public IReadOnlyList<string> Targets { get; }

        public double Gain { get; }

        public double Half { get; }

        public double Multiplier(double level)
        {
            double reached = Math.Max(0.0, level);
            return 1.0 + (Gain * reached / (reached + Half));
        }
    }
}
