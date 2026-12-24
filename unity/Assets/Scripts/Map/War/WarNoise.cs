using UnityEngine;

namespace GS.Unity.Map
{
    internal static class WarNoise
    {
        public static float Sample(float across, float along, int seed)
        {
            int col = Mathf.FloorToInt(across);
            int row = Mathf.FloorToInt(along);
            float mixX = Mathf.SmoothStep(0f, 1f, across - col);
            float mixY = Mathf.SmoothStep(0f, 1f, along - row);
            float low = Mathf.Lerp(PropHash.Unit(col, row, seed), PropHash.Unit(col + 1, row, seed), mixX);
            float high = Mathf.Lerp(PropHash.Unit(col, row + 1, seed), PropHash.Unit(col + 1, row + 1, seed), mixX);
            return Mathf.Lerp(low, high, mixY);
        }
    }
}
