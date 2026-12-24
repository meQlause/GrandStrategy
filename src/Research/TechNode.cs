using System;
using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechNode
    {
        internal TechNode(int index, TechDefinition definition, int branch, int lane)
        {
            Index = index;
            Definition = definition;
            Branch = branch;
            Lane = lane;
        }

        public int Index { get; }

        public TechDefinition Definition { get; }

        public int Branch { get; }

        public int Lane { get; }

        public string TechId => Definition.TechId;

        public string Name => Definition.Name;

        public double Year => Definition.Year;

        public TechDesign Design => Definition.Design;

        public double Cost { get; internal set; }

        public IReadOnlyList<IReadOnlyList<int>> Needs { get; internal set; } = Array.Empty<IReadOnlyList<int>>();
    }
}
