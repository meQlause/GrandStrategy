using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class PartTrimmer
    {
        private const float KeptShare = 0.22f;

        private readonly List<MeshPart> _parts = new List<MeshPart>();
        private Vector3 _low = new Vector3(float.MaxValue);
        private Vector3 _high = new Vector3(float.MinValue);

        public void Record(IReadOnlyList<ShapeVertex> vertices, IReadOnlyList<int> triangles, int start)
        {
            var low = new Vector3(float.MaxValue);
            var high = new Vector3(float.MinValue);
            for (int index = start; index < triangles.Count; index++)
            {
                Vector3 place = vertices[triangles[index]].Position;
                low = Vector3.Min(low, place);
                high = Vector3.Max(high, place);
            }

            if (triangles.Count > start)
            {
                _low = Vector3.Min(_low, low);
                _high = Vector3.Max(_high, high);
                _parts.Add(new MeshPart(start, triangles.Count - start, (high - low).Length()));
            }
        }

        public ShapeMesh Trim(IReadOnlyList<ShapeVertex> vertices, IReadOnlyList<int> triangles, int budget)
        {
            int spare = (triangles.Count / 3) - budget;
            if (budget <= 0 || spare <= 0)
            {
                return new ShapeMesh(vertices, triangles);
            }

            float kept = (_high - _low).Length() * KeptShare;
            var dropped = new HashSet<int>();
            foreach (MeshPart part in _parts.Where(item => item.Reach < kept).OrderBy(item => item.Reach))
            {
                if (spare <= 0)
                {
                    break;
                }

                spare -= part.Count / 3;
                dropped.Add(part.Start);
            }

            return Compact(new ShapeMesh(vertices, triangles), dropped);
        }

        private ShapeMesh Compact(ShapeMesh whole, HashSet<int> dropped)
        {
            var places = new Dictionary<int, int>();
            var used = new List<ShapeVertex>();
            var corners = new List<int>();
            foreach (MeshPart part in _parts.Where(item => !dropped.Contains(item.Start)))
            {
                for (int index = part.Start; index < part.Start + part.Count; index++)
                {
                    int corner = whole.Triangles[index];
                    if (!places.TryGetValue(corner, out int place))
                    {
                        place = used.Count;
                        places[corner] = place;
                        used.Add(whole.Vertices[corner]);
                    }

                    corners.Add(place);
                }
            }

            return new ShapeMesh(used, corners);
        }
    }
}
