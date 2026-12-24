using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal static class EarClipper
    {
        public static List<int> Triangulate(IReadOnlyList<Vector2> outline)
        {
            var open = new List<int>(outline.Count);
            for (int index = 0; index < outline.Count; index++)
            {
                open.Add(index);
            }

            var triangles = new List<int>(outline.Count * 3);
            while (open.Count > 2)
            {
                int ear = FindEar(outline, open);
                triangles.Add(open[(ear + open.Count - 1) % open.Count]);
                triangles.Add(open[ear]);
                triangles.Add(open[(ear + 1) % open.Count]);
                open.RemoveAt(ear);
            }

            return triangles;
        }

        private static int FindEar(IReadOnlyList<Vector2> outline, List<int> open)
        {
            for (int index = 0; index < open.Count; index++)
            {
                if (IsEar(outline, open, index))
                {
                    return index;
                }
            }

            return 0;
        }

        private static bool IsEar(IReadOnlyList<Vector2> outline, List<int> open, int index)
        {
            int before = open[(index + open.Count - 1) % open.Count];
            int after = open[(index + 1) % open.Count];
            Vector2 first = outline[before];
            Vector2 second = outline[open[index]];
            Vector2 third = outline[after];
            if (Outline.Cross(second - first, third - second) <= 1e-9f)
            {
                return false;
            }

            foreach (int other in open)
            {
                bool isCorner = other == before || other == open[index] || other == after;
                if (!isCorner && Holds(first, second, third, outline[other]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Holds(Vector2 first, Vector2 second, Vector2 third, Vector2 place)
        {
            return Outline.Cross(second - first, place - first) >= 0f
                && Outline.Cross(third - second, place - second) >= 0f
                && Outline.Cross(first - third, place - third) >= 0f;
        }
    }
}
