using System;
using System.Collections.Generic;

namespace GS.Shapes
{
    internal sealed class PartFrame
    {
        public PartFrame(PartSkin skin)
        {
            Skin = skin;
        }

        public PartSkin Skin { get; }
        public Formula When { get; set; } = new Formula(1f);
        public Formula Count { get; set; } = new Formula(1f);
        public Formula[] Place { get; set; } = Array.Empty<Formula>();
        public Formula[] Turn { get; set; } = Array.Empty<Formula>();
        public Formula[] Size { get; set; } = Array.Empty<Formula>();

        public IReadOnlyList<KeyValuePair<string, Formula>> Lets { get; set; } =
            Array.Empty<KeyValuePair<string, Formula>>();

        public int Detail { get; set; } = 2;
        public bool IsRow { get; set; }
        public bool IsMirrored { get; set; }
    }
}
