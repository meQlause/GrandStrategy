using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class MeshWriter
    {
        private const float Tiny = 1e-15f;

        private readonly List<ShapeVertex> _vertices = new List<ShapeVertex>();
        private readonly List<int> _triangles = new List<int>();
        private readonly Dictionary<MeshCell, List<int>> _around = new Dictionary<MeshCell, List<int>>();
        private readonly Dictionary<MeshCell, List<int>> _written = new Dictionary<MeshCell, List<int>>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly PartTrimmer _parts = new PartTrimmer();
        private float _smoothCosine;

        public void Write(FacetSoup soup, Matrix4x4 world, float smoothCosine)
        {
            _smoothCosine = smoothCosine;
            int start = _triangles.Count;
            bool isFlipped = world.GetDeterminant() < 0f;
            Prepare(soup, world);
            for (int facet = 0; facet < soup.Count; facet++)
            {
                if (_normals[facet].LengthSquared() < Tiny)
                {
                    continue;
                }

                for (int corner = 0; corner < 3; corner++)
                {
                    int index = isFlipped ? 2 - corner : corner;
                    Vector3 place = Vector3.Transform(soup.Corner(facet, index), world);
                    _triangles.Add(VertexAt(place, facet, soup.Skin(facet)));
                }
            }

            soup.Clear();
            _parts.Record(_vertices, _triangles, start);
        }

        public ShapeMesh Finish(int budget)
        {
            ShapeMesh mesh = _parts.Trim(_vertices, _triangles, budget);
            return new ShapeMesh(VertexShade.Apply(mesh.Vertices, mesh.Triangles), mesh.Triangles);
        }

        private static void Append(Dictionary<MeshCell, List<int>> table, MeshCell key, int item)
        {
            if (!table.TryGetValue(key, out List<int>? items))
            {
                items = new List<int>();
                table[key] = items;
            }

            items.Add(item);
        }

        private void Prepare(FacetSoup soup, Matrix4x4 world)
        {
            _around.Clear();
            _written.Clear();
            _normals.Clear();
            float sign = world.GetDeterminant() < 0f ? -1f : 1f;
            for (int facet = 0; facet < soup.Count; facet++)
            {
                Vector3 first = Vector3.Transform(soup.Corner(facet, 0), world);
                Vector3 second = Vector3.Transform(soup.Corner(facet, 1), world);
                Vector3 third = Vector3.Transform(soup.Corner(facet, 2), world);
                _normals.Add(Vector3.Cross(second - first, third - first) * sign);
                Append(_around, new MeshCell(first), facet);
                Append(_around, new MeshCell(second), facet);
                Append(_around, new MeshCell(third), facet);
            }
        }

        private int VertexAt(Vector3 place, int facet, ShapeSkin skin)
        {
            MeshCell key = new MeshCell(place);
            Vector3 normal = SmoothNormal(key, facet);
            if (_written.TryGetValue(key, out List<int>? known))
            {
                foreach (int index in known)
                {
                    ShapeVertex other = _vertices[index];
                    if (Vector3.Dot(other.Normal, normal) > 0.999f && other.Skin.Equals(skin))
                    {
                        return index;
                    }
                }
            }

            _vertices.Add(new ShapeVertex(place, normal, skin, 1f));
            Append(_written, key, _vertices.Count - 1);
            return _vertices.Count - 1;
        }

        private Vector3 SmoothNormal(MeshCell key, int facet)
        {
            Vector3 own = Vector3.Normalize(_normals[facet]);
            Vector3 sum = Vector3.Zero;
            foreach (int other in _around[key])
            {
                Vector3 side = _normals[other];
                if (side.LengthSquared() > Tiny && Vector3.Dot(Vector3.Normalize(side), own) > _smoothCosine)
                {
                    sum += side;
                }
            }

            return Vector3.Normalize(sum);
        }
    }
}
