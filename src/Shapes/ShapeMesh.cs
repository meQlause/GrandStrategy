using System.Collections.Generic;

namespace GS.Shapes
{
    public sealed class ShapeMesh
    {
        public ShapeMesh(IReadOnlyList<ShapeVertex> vertices, IReadOnlyList<int> triangles)
        {
            Vertices = vertices;
            Triangles = triangles;
        }

        public IReadOnlyList<ShapeVertex> Vertices { get; }
        public IReadOnlyList<int> Triangles { get; }
    }
}
