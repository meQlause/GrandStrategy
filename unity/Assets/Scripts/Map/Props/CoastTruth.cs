using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CoastTruth
    {
        private static readonly Vector2[] Offsets =
        {
            Vector2.zero,
            Vector2.right,
            Vector2.left,
            Vector2.up,
            Vector2.down,
        };

        private readonly WorldMap25D _map;
        private readonly float _margin;

        public CoastTruth(WorldMap25D map, float margin)
        {
            _map = map;
            _margin = margin;
        }

        public bool IsSea(Vector3 point)
        {
            return _map.Land.CoastDistance(point.x, point.z) < 0f;
        }

        public bool IsGridSea(Vector3 point)
        {
            return IsGridAll(point, true);
        }

        public bool IsGridLand(Vector3 point)
        {
            return IsGridAll(point, false);
        }

        public float CoastDistance(Vector3 point)
        {
            return _map.Land.CoastDistance(point.x, point.z);
        }

        private bool IsGridAll(Vector3 point, bool wantSea)
        {
            foreach (Vector2 offset in Offsets)
            {
                float meters = _map.Surface.MetersAt(point.x + offset.x * _margin, point.z + offset.y * _margin);
                if ((meters < 0f) != wantSea)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
