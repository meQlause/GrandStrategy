using System.Collections.Generic;

namespace GS.Core
{
    public sealed class GrowthPolicy
    {
        public GrowthPolicy(IReadOnlyList<GrowthDriver> drivers, double gain, double reference)
        {
            Drivers = drivers;
            Gain = gain;
            Reference = reference;
        }

        public IReadOnlyList<GrowthDriver> Drivers { get; }

        public double Gain { get; }

        public double Reference { get; }
    }
}
