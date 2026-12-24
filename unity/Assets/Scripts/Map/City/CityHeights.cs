using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class CityHeights
    {
        public const float DryShore = 0.012f;

        private const int SmoothPasses = 14;
        private const float RampPoints = 5f;
        private const float LeastShare = 0.55f;

        public static float[] Road(IReadOnlyList<Vector2> line, ICityGround ground, CityTrackConfig tracks)
        {
            float[] heights = Ground(line, ground);
            int start = 0;
            for (int index = 0; index <= line.Count; index++)
            {
                if (index < line.Count && ground.CoastAt(line[index]) < DryShore)
                {
                    continue;
                }

                for (int inner = start; inner < index; inner++)
                {
                    heights[inner] = Bridge(inner - start, index - start, tracks);
                }

                start = index + 1;
            }

            return heights;
        }

        public static float Bridge(int index, int count, CityTrackConfig tracks)
        {
            float ramp = Mathf.Min(index + 1, count - index) / RampPoints;
            return (tracks.bridgeHeight * Mathf.Min(1f, ramp)) + tracks.lift;
        }

        public static float[] Maglev(IReadOnlyList<Vector2> line, ICityGround ground, CityTrackConfig tracks)
        {
            float[] floor = Ground(line, ground);
            float[] heights = floor.Select(height => height + tracks.maglevHeight).ToArray();
            for (int pass = 0; pass < SmoothPasses; pass++)
            {
                for (int index = 1; index < heights.Length - 1; index++)
                {
                    float even = (heights[index - 1] + heights[index] + heights[index + 1]) / 3f;
                    heights[index] = Mathf.Max(even, floor[index] + (tracks.maglevHeight * LeastShare));
                }
            }

            return heights;
        }

        private static float[] Ground(IReadOnlyList<Vector2> line, ICityGround ground)
        {
            return line.Select(spot => Mathf.Max(0f, ground.HeightAt(spot))).ToArray();
        }
    }
}
