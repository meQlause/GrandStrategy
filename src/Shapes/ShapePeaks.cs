using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GS.Shapes
{
    public static class ShapePeaks
    {
        private const int Most = 12;
        private const float LowShare = 0.4f;
        private const float GapShare = 0.07f;
        private const float RimShare = 0.04f;

        public static IReadOnlyList<Vector3> Find(ShapeMesh mesh)
        {
            IReadOnlyList<ShapeVertex> vertices = mesh?.Vertices ?? throw new ArgumentNullException(nameof(mesh));
            var peaks = new List<Vector3>();
            if (vertices.Count == 0)
            {
                return peaks;
            }

            List<Vector3> places = vertices.Select(item => item.Position).OrderByDescending(item => item.Z).ToList();
            float top = places[0].Z;
            float low = places[places.Count - 1].Z;
            float reach = places.Max(item => item.X) - places.Min(item => item.X);
            float floor = low + ((top - low) * LowShare);
            foreach (Vector3 place in places.TakeWhile(item => item.Z >= floor))
            {
                if (peaks.Count < Most && peaks.TrueForAll(item => Flat(item, place) > reach * GapShare))
                {
                    peaks.Add(Middle(places, place, reach * GapShare, (top - low) * RimShare));
                }
            }

            return peaks;
        }

        private static float Flat(Vector3 first, Vector3 second) =>
            new Vector2(first.X - second.X, first.Y - second.Y).Length();

        private static Vector3 Middle(List<Vector3> places, Vector3 peak, float gap, float rim)
        {
            Vector3 low = peak;
            Vector3 high = peak;
            foreach (Vector3 place in places)
            {
                if (peak.Z - place.Z <= rim && place.Z <= peak.Z && Flat(place, peak) <= gap)
                {
                    low = Vector3.Min(low, place);
                    high = Vector3.Max(high, place);
                }
            }

            return new Vector3((low.X + high.X) * 0.5f, (low.Y + high.Y) * 0.5f, peak.Z);
        }
    }
}
