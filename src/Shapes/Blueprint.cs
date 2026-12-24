using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class Blueprint
    {
        private readonly IReadOnlyList<KeyValuePair<string, Formula>> _lets;
        private readonly IReadOnlyList<PartNode> _parts;

        public Blueprint(IReadOnlyList<KeyValuePair<string, Formula>> lets, IReadOnlyList<PartNode> parts)
        {
            _lets = lets;
            _parts = parts;
        }

        public void Build(ShapeBrush brush)
        {
            ShapeScope scope = brush.Scope.Child();
            foreach (KeyValuePair<string, Formula> pair in _lets)
            {
                scope.Set(pair.Key, pair.Value.Read(scope));
            }

            ShapeBrush child = brush.Child(scope, Matrix4x4.Identity);
            foreach (PartNode part in _parts)
            {
                part.Build(child);
            }
        }
    }
}
