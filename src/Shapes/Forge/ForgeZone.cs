using System.Collections.Generic;

namespace GS.Shapes
{
    internal sealed class ForgeZone
    {
        public ForgeZone(IReadOnlyDictionary<string, IReadOnlyList<ShapeColor[]>> schemes, ForgePattern[] patterns)
        {
            Schemes = schemes;
            Patterns = patterns;
        }

        public IReadOnlyDictionary<string, IReadOnlyList<ShapeColor[]>> Schemes { get; }
        public IReadOnlyList<ForgePattern> Patterns { get; }
    }
}
