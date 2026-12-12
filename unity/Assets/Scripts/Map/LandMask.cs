using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class LandMask
    {
        private readonly CoastField _coast;
        private readonly Color32[] _ids;
        private readonly int _idWidth;
        private readonly int _idHeight;

        public LandMask(CoastField coast, Texture2D ids)
        {
            _coast = coast;
            _ids = ids != null && ids.isReadable ? ids.GetPixels32() : null;
            _idWidth = ids != null ? ids.width : 1;
            _idHeight = ids != null ? ids.height : 1;
        }

        public bool IsCountryLand(float worldX, float worldZ)
        {
            if (_ids == null)
            {
                return true;
            }

            int px = Mathf.Clamp(Mathf.FloorToInt((worldX / WorldMap25D.MapWidth + 0.5f) * _idWidth), 0, _idWidth - 1);
            int py = Mathf.Clamp(
                Mathf.FloorToInt((worldZ / WorldMap25D.MapHeight + 0.5f) * _idHeight),
                0,
                _idHeight - 1
            );
            Color32 id = _ids[py * _idWidth + px];
            return id.r != 0 || id.g != 0;
        }

        public float CoastDistance(float worldX, float worldZ)
        {
            return _coast.DistanceAt(worldX, worldZ);
        }
    }
}
