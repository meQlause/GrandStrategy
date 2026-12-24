using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal static class Hull2
    {
        public static List<Vector2> Wrap(List<Vector2> points)
        {
            points.Sort(Order);
            var chain = new List<Vector2>();
            foreach (Vector2 point in points)
            {
                Extend(chain, point, 0);
            }

            int floor = chain.Count - 1;
            for (int index = points.Count - 2; index >= 0; index--)
            {
                Extend(chain, points[index], floor);
            }

            chain.RemoveAt(chain.Count - 1);
            return chain;
        }

        private static int Order(Vector2 left, Vector2 right)
        {
            int across = left.X.CompareTo(right.X);
            return across != 0 ? across : left.Y.CompareTo(right.Y);
        }

        private static void Extend(List<Vector2> chain, Vector2 point, int floor)
        {
            while (chain.Count > floor + 1 && Turn(chain, point) <= 1e-7f)
            {
                chain.RemoveAt(chain.Count - 1);
            }

            chain.Add(point);
        }

        private static float Turn(List<Vector2> chain, Vector2 point)
        {
            Vector2 last = chain[chain.Count - 1];
            return Outline.Cross(last - chain[chain.Count - 2], point - last);
        }
    }
}
