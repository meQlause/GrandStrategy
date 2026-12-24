using UnityEngine;

namespace GS.Unity.Map
{
    internal static class CitySlope
    {
        private const float Probe = 0.02f;

        public static float SteepAt(ICityGround ground, Vector2 spot) => Rise(ground, spot, Probe).magnitude;

        public static Vector2 Rise(ICityGround ground, Vector2 spot, float probe)
        {
            var east = new Vector2(probe, 0f);
            var north = new Vector2(0f, probe);
            float riseX = ground.HeightAt(spot + east) - ground.HeightAt(spot - east);
            float riseY = ground.HeightAt(spot + north) - ground.HeightAt(spot - north);
            return new Vector2(riseX, riseY) / (2f * probe);
        }

        public static Vector2 Inland(ICityGround ground, Vector2 spot, float probe)
        {
            var east = new Vector2(probe, 0f);
            var north = new Vector2(0f, probe);
            float riseX = ground.CoastAt(spot + east) - ground.CoastAt(spot - east);
            float riseY = ground.CoastAt(spot + north) - ground.CoastAt(spot - north);
            return new Vector2(riseX, riseY).normalized;
        }
    }
}
