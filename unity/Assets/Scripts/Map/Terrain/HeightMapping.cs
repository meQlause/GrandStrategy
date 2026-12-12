using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class HeightMapping
    {
        private readonly TerrainHdSettings _settings;
        private readonly CoastField _coast;

        public HeightMapping(TerrainHdSettings settings, CoastField coast)
        {
            _settings = settings;
            _coast = coast;
        }

        public int SeamBlendCells => _settings.seamBlendCells;

        public float ToWorldY(float meters, Vector2 world, float cellSize)
        {
            float distance = _coast.DistanceAt(world.x, world.y);
            float flat = _settings.coastFlatCells * cellSize;
            if (Mathf.Abs(distance) < flat)
            {
                return 0f;
            }

            if (meters > 0f)
            {
                float rise = Mathf.Pow(Mathf.Clamp01(meters / _settings.heightLandTopM), _settings.heightLandExponent);
                float land = Mathf.Lerp(_settings.heightLandLiftY, WorldMap25D.MaxLandY, rise);
                return land * CoastFactor(land, distance - flat);
            }

            float depth = Mathf.Sqrt(Mathf.Clamp01(-meters / _settings.seaDepthRangeM));
            return Mathf.Lerp(_settings.heightSeaShallowY, _settings.heightSeaDeepY, depth);
        }

        private float CoastFactor(float land, float distance)
        {
            if (distance <= 0f)
            {
                return 0f;
            }

            float plain = 1f - Mathf.Exp(-distance * _settings.beachSlope / land);
            float steep = Mathf.SmoothStep(0f, 1f, distance / _settings.beachRampUnits);
            float lift = _settings.heightLandLiftY;
            return Mathf.Lerp(plain, steep, Mathf.SmoothStep(lift * 1.3f, lift * 2.5f, land));
        }
    }
}
