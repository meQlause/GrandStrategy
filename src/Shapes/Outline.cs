using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal static class Outline
    {
        private const float SharpLimit = 3f;

        public static List<Vector2> FromRows(IReadOnlyList<float[]> points)
        {
            var outline = new List<Vector2>(points.Count);
            foreach (float[] point in points)
            {
                outline.Add(new Vector2(point[0], point[1]));
            }

            if (Area(outline) < 0f)
            {
                outline.Reverse();
            }

            return outline;
        }

        public static List<Vector2> Chamfer(List<Vector2> outline, float width)
        {
            if (width <= 0f)
            {
                return outline;
            }

            var cut = new List<Vector2>(outline.Count * 2);
            for (int index = 0; index < outline.Count; index++)
            {
                Vector2 here = outline[index];
                cut.Add(Toward(here, outline[(index + outline.Count - 1) % outline.Count], width));
                cut.Add(Toward(here, outline[(index + 1) % outline.Count], width));
            }

            return cut;
        }

        public static List<Vector2> Inset(List<Vector2> outline, float width)
        {
            var moved = new List<Vector2>(outline.Count);
            for (int index = 0; index < outline.Count; index++)
            {
                Vector2 here = outline[index];
                Vector2 before = Inward(outline[(index + outline.Count - 1) % outline.Count], here);
                Vector2 after = Inward(here, outline[(index + 1) % outline.Count]);
                Vector2 middle = before + after;
                float spread = MathF.Max(middle.LengthSquared() * 0.5f, 1f / SharpLimit);
                moved.Add(here + (middle * width / spread));
            }

            return moved;
        }

        public static float Area(IReadOnlyList<Vector2> outline)
        {
            float area = 0f;
            for (int index = 0; index < outline.Count; index++)
            {
                area += Cross(outline[index], outline[(index + 1) % outline.Count]);
            }

            return area * 0.5f;
        }

        public static float Cross(Vector2 left, Vector2 right) => (left.X * right.Y) - (left.Y * right.X);

        private static Vector2 Toward(Vector2 from, Vector2 target, float width)
        {
            Vector2 way = target - from;
            float length = MathF.Max(way.Length(), 1e-5f);
            return from + (way / length * MathF.Min(width, length * 0.45f));
        }

        private static Vector2 Inward(Vector2 from, Vector2 target)
        {
            Vector2 way = target - from;
            float length = MathF.Max(way.Length(), 1e-5f);
            return new Vector2(-way.Y, way.X) / length;
        }
    }
}
