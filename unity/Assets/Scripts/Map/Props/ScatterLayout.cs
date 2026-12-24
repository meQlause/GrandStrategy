using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct ScatterSpot
    {
        public ScatterSpot(Vector2 center, float yaw, float threshold)
        {
            Center = center;
            Yaw = yaw;
            Threshold = threshold;
        }

        public Vector2 Center { get; }
        public float Yaw { get; }
        public float Threshold { get; }
    }

    internal static class ScatterLayout
    {
        private const float LastThreshold = 0.95f;
        private const float QuarterTurn = 90f;
        private const float FullTurn = 360f;

        public static List<ScatterSpot> Rings(int rings, float spacing)
        {
            var centers = new List<Vector2>();
            float rise = Mathf.Sqrt(3f) * 0.5f;
            for (int row = -rings; row <= rings; row++)
            {
                int first = Mathf.Max(-rings, -row - rings);
                int last = Mathf.Min(rings, -row + rings);
                for (int column = first; column <= last; column++)
                {
                    centers.Add(new Vector2(column + (row * 0.5f), row * rise) * spacing);
                }
            }

            centers.Sort((left, right) => left.sqrMagnitude.CompareTo(right.sqrMagnitude));
            var spots = new List<ScatterSpot>();
            for (int index = 0; index < centers.Count; index++)
            {
                float yaw = Mathf.Floor(PropHash.Unit(rings, index, 1) * 4f) * QuarterTurn;
                spots.Add(new ScatterSpot(centers[index], yaw, LastThreshold * index / centers.Count));
            }

            return spots;
        }

        public static List<ScatterSpot> Grid(int perSide, float span, float jitter, int seed)
        {
            var spots = new List<ScatterSpot>();
            float step = span / perSide;
            for (int index = 0; index < perSide * perSide; index++)
            {
                var cell = new Vector2((index % perSide) + 0.5f, (index / perSide) + 0.5f) * step;
                var shift = new Vector2(PropHash.Unit(seed, index, 1) - 0.5f, PropHash.Unit(seed, index, 2) - 0.5f);
                Vector2 center = cell + (shift * step * jitter) - (Vector2.one * span * 0.5f);
                float yaw = PropHash.Unit(seed, index, 3) * FullTurn;
                spots.Add(new ScatterSpot(center, yaw, PropHash.Unit(seed, index, 4) * LastThreshold));
            }

            return spots;
        }
    }
}
