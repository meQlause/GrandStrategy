using UnityEngine;

namespace GS.Unity.Map
{
    internal static class CityHash
    {
        private const uint First = 73856093u;
        private const uint Second = 19349663u;
        private const uint Third = 83492791u;
        private const uint Mixer = 1274126177u;
        private const float Top = 16777216f;
        private const float Grain = 2000f;

        public static float Unit(int first, int second, int salt)
        {
            uint mixed = unchecked(((uint)first * First) ^ ((uint)second * Second) ^ ((uint)salt * Third));
            mixed ^= mixed >> 13;
            mixed = unchecked(mixed * Mixer);
            mixed ^= mixed >> 16;
            return (mixed & 0xffffff) / Top;
        }

        public static float At(Vector2 spot, int salt)
        {
            return Unit(Mathf.RoundToInt(spot.x * Grain), Mathf.RoundToInt(spot.y * Grain), salt);
        }

        public static float Noise(Vector2 spot, int salt)
        {
            int col = Mathf.FloorToInt(spot.x);
            int row = Mathf.FloorToInt(spot.y);
            float partX = Ease(spot.x - col);
            float partY = Ease(spot.y - row);
            float low = Mathf.Lerp(Unit(col, row, salt), Unit(col + 1, row, salt), partX);
            float high = Mathf.Lerp(Unit(col, row + 1, salt), Unit(col + 1, row + 1, salt), partX);
            return Mathf.Lerp(low, high, partY);
        }

        public static float Rise(float from, float target, float value)
        {
            return Ease(Mathf.Clamp01((value - from) / (target - from)));
        }

        private static float Ease(float part) => part * part * (3f - (2f * part));
    }
}
