using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SeaSpots
    {
        private const int Angles = 16;
        private const int Rings = 14;

        private readonly LandMask _land;

        public SeaSpots(LandMask land)
        {
            _land = land;
        }

        public bool Near(Vector2 from, Vector2 bias, float reach, out Vector2 spot)
        {
            spot = from;
            float best = float.MaxValue;
            for (int ring = 0; ring < Rings; ring++)
            {
                float radius = reach * (ring + 1f) / Rings;
                for (int step = 0; step < Angles; step++)
                {
                    float angle = step * Mathf.PI * 2f / Angles;
                    var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    Vector2 point = from + way * radius;
                    float cost = radius * (1f - 0.6f * Vector2.Dot(way, bias));
                    if (cost < best && IsOpen(point, reach * 0.045f))
                    {
                        best = cost;
                        spot = point;
                    }
                }
            }

            return best < float.MaxValue;
        }

        public bool IsOpen(Vector2 point, float clearance)
        {
            return IsSea(point)
                && IsSea(point + Vector2.right * clearance)
                && IsSea(point + Vector2.left * clearance)
                && IsSea(point + Vector2.up * clearance)
                && IsSea(point + Vector2.down * clearance);
        }

        private bool IsSea(Vector2 point) => _land.CoastDistance(point.x, point.y) < 0f;
    }
}
