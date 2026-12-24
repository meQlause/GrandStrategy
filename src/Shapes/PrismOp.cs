using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class PrismOp : IShapeOp
    {
        private readonly IReadOnlyList<Formula[]> _outline;
        private readonly IReadOnlyList<Formula[]> _rows;
        private readonly PrismSpec _spec;

        public PrismOp(IReadOnlyList<Formula[]> outline, IReadOnlyList<Formula[]> rows, PrismSpec spec)
        {
            _outline = outline;
            _rows = rows;
            _spec = spec;
        }

        public void Build(ShapeBrush brush)
        {
            float chamfer = brush.Detail < 2 ? brush.Read(_spec.Corner) : 0f;
            List<Vector2> outline = Outline.Chamfer(Outline.FromRows(brush.Rows(_outline)), chamfer);
            List<float[]> rows = _rows.Count > 0 ? brush.Rows(_rows) : Plain(brush);
            List<Vector3>? lower = null;
            for (int index = 0; index < rows.Count; index++)
            {
                List<Vector2> ring = RingAt(outline, rows[index]);
                List<Vector3> upper = Lift(ring, rows[index][0]);
                if (lower != null)
                {
                    brush.Soup.Strip(lower, upper, true, SkinAt(brush, rows.Count, index));
                }

                if (index == 0 || index == rows.Count - 1)
                {
                    Cap(brush, ring, upper, index > 0);
                }

                lower = upper;
            }

            brush.Commit(ShapeBrush.Crisp);
        }

        private static List<Vector2> RingAt(List<Vector2> outline, float[] row)
        {
            List<Vector2> ring = row.Length > 1 && row[1] != 0f ? Outline.Inset(outline, row[1]) : outline;
            if (row.Length < 3)
            {
                return ring;
            }

            var shift = new Vector2(row[2], row.Length > 3 ? row[3] : 0f);
            return ring.ConvertAll(point => point + shift);
        }

        private static void Cap(ShapeBrush brush, List<Vector2> flat, List<Vector3> ring, bool isTop)
        {
            List<int> corners = EarClipper.Triangulate(flat);
            for (int index = 0; index < corners.Count; index += 3)
            {
                Vector3 first = ring[corners[index]];
                Vector3 second = ring[corners[index + (isTop ? 1 : 2)]];
                Vector3 third = ring[corners[index + (isTop ? 2 : 1)]];
                brush.Soup.Triangle(first, second, third, brush.Skin);
            }
        }

        private ShapeSkin SkinAt(ShapeBrush brush, int count, int index)
        {
            bool isEdge = _rows.Count == 0 && count > 2 && index != 2;
            return isEdge ? brush.Skin.AsEdge() : brush.Skin;
        }

        private List<float[]> Plain(ShapeBrush brush)
        {
            float thick = brush.Read(_spec.Thick);
            float bevel = brush.Bevel(_spec.Bevel);
            float start = _spec.Plane == ShapePlane.Top ? 0f : -thick * 0.5f;
            return bevel > 0f
                ? new List<float[]>
                {
                    new[] { start, bevel },
                    new[] { start + bevel, 0f },
                    new[] { start + thick - bevel, 0f },
                    new[] { start + thick, bevel },
                }
                : new List<float[]> { new[] { start, 0f }, new[] { start + thick, 0f } };
        }

        private List<Vector3> Lift(List<Vector2> ring, float height)
        {
            return _spec.Plane switch
            {
                ShapePlane.Side => ring.ConvertAll(point => new Vector3(point.X, -height, point.Y)),
                ShapePlane.Front => ring.ConvertAll(point => new Vector3(height, point.X, point.Y)),
                _ => ring.ConvertAll(point => new Vector3(point.X, point.Y, height)),
            };
        }
    }
}
