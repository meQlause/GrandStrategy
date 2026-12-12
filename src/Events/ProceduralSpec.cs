using System.Collections.Generic;

namespace GS.Events
{
    public sealed class ProceduralSpec
    {
        public ProceduralSpec(IReadOnlyList<string> names, double minMagnitude, double maxMagnitude)
        {
            Names = names;
            MinMagnitude = minMagnitude;
            MaxMagnitude = maxMagnitude;
        }

        public IReadOnlyList<string> Names { get; }

        public double MinMagnitude { get; }

        public double MaxMagnitude { get; }
    }
}
