using System.Collections.Generic;

namespace GS.Research
{
    public sealed class DirectionDefinition
    {
        public DirectionDefinition(string name, IReadOnlyDictionary<string, double> weights)
        {
            Name = name;
            Weights = weights;
        }

        public string Name { get; }

        public IReadOnlyDictionary<string, double> Weights { get; }
    }
}
