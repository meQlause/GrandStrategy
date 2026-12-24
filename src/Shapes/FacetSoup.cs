using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class FacetSoup
    {
        private readonly List<Vector3> _corners = new List<Vector3>();
        private readonly List<ShapeSkin> _skins = new List<ShapeSkin>();

        public int Count => _skins.Count;

        public Vector3 Corner(int facet, int index) => _corners[(facet * 3) + index];

        public ShapeSkin Skin(int facet) => _skins[facet];

        public void Triangle(Vector3 first, Vector3 second, Vector3 third, ShapeSkin skin)
        {
            _corners.Add(first);
            _corners.Add(second);
            _corners.Add(third);
            _skins.Add(skin);
        }

        public void Strip(IReadOnlyList<Vector3> lower, IReadOnlyList<Vector3> upper, bool isClosed, ShapeSkin skin)
        {
            int count = isClosed ? lower.Count : lower.Count - 1;
            for (int index = 0; index < count; index++)
            {
                int next = (index + 1) % lower.Count;
                Triangle(lower[index], lower[next], upper[next], skin);
                Triangle(lower[index], upper[next], upper[index], skin);
            }
        }

        public void Fan(IReadOnlyList<Vector3> ring, bool isUp, ShapeSkin skin)
        {
            for (int index = 1; index < ring.Count - 1; index++)
            {
                Triangle(ring[0], ring[isUp ? index : index + 1], ring[isUp ? index + 1 : index], skin);
            }
        }

        public bool IsInsideOut()
        {
            float volume = 0f;
            for (int facet = 0; facet < Count; facet++)
            {
                volume += Vector3.Dot(Corner(facet, 0), Vector3.Cross(Corner(facet, 1), Corner(facet, 2)));
            }

            return volume < 0f;
        }

        public FacetSoup Reversed()
        {
            var turned = new FacetSoup();
            for (int facet = 0; facet < Count; facet++)
            {
                turned.Triangle(Corner(facet, 0), Corner(facet, 2), Corner(facet, 1), Skin(facet));
            }

            return turned;
        }

        public void Clear()
        {
            _corners.Clear();
            _skins.Clear();
        }
    }
}
