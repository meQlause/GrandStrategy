using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TierDefinition
    {
        public TierDefinition(double threshold, string name, IReadOnlyDictionary<string, GainRange> gains)
        {
            Threshold = threshold;
            Name = name;
            Gains = gains;
        }

        public double Threshold { get; }

        public string Name { get; }

        public IReadOnlyDictionary<string, GainRange> Gains { get; }
    }
}
