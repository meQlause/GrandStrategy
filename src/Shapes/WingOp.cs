using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class WingOp : IShapeOp
    {
        private static readonly Vector2[] Fine =
        {
            new Vector2(0f, 0f),
            new Vector2(0.12f, 0.36f),
            new Vector2(0.35f, 0.5f),
            new Vector2(0.7f, 0.28f),
            new Vector2(1f, 0.03f),
            new Vector2(1f, -0.03f),
            new Vector2(0.7f, -0.28f),
            new Vector2(0.35f, -0.5f),
            new Vector2(0.12f, -0.36f),
        };

        private static readonly Vector2[] Coarse =
        {
            new Vector2(0f, 0f),
            new Vector2(0.4f, 0.5f),
            new Vector2(1f, 0f),
            new Vector2(0.4f, -0.5f),
        };

        private readonly IReadOnlyList<Formula[]> _sections;

        public WingOp(IReadOnlyList<Formula[]> sections)
        {
            _sections = sections;
        }

        public void Build(ShapeBrush brush)
        {
            List<float[]> sections = brush.Rows(_sections);
            Vector3 span = PlaceOf(sections[sections.Count - 1]) - PlaceOf(sections[0]);
            span.X = 0f;
            Vector3 thick = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, span));
            Vector2[] profile = brush.Detail == 0 ? Fine : Coarse;
            var rings = new List<List<Vector3>>(sections.Count);
            foreach (float[] section in sections)
            {
                var ring = new List<Vector3>(profile.Length);
                foreach (Vector2 point in profile)
                {
                    Vector3 back = Vector3.UnitX * (-point.X * section[3]);
                    ring.Add(PlaceOf(section) + back + (thick * (point.Y * section[4])));
                }

                rings.Add(ring);
            }

            RingSkin.Build(brush, rings, false, ShapeBrush.Round);
        }

        private static Vector3 PlaceOf(float[] section) => new Vector3(section[0], section[1], section[2]);
    }
}
