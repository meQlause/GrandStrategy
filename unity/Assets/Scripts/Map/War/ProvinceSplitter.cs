using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class ProvinceSplitter
    {
        private const int Rounds = 10;

        public static Vector2[] Centers(WarGrid grid, int[] cells, int count)
        {
            Vector2[] centers = Seeds(grid, cells, count);
            var owner = new int[cells.Length];
            for (int round = 0; round < Rounds; round++)
            {
                Assign(grid, cells, centers, owner);
                Recenter(grid, cells, centers, owner);
            }

            return centers;
        }

        public static int[][] Share(
            WarGrid grid,
            int[] cells,
            List<(Vector2 Spot, float Weight, int Seat)> anchors,
            int count
        )
        {
            var groups = new List<int>[count];
            for (int seat = 0; seat < count; seat++)
            {
                groups[seat] = new List<int>();
            }

            foreach (int cell in cells)
            {
                Vector2 point = grid.Center(cell);
                float best = float.MaxValue;
                int owner = 0;
                foreach ((Vector2 spot, float weight, int seat) in anchors)
                {
                    float gap = (spot - point).sqrMagnitude * weight;
                    owner = gap < best ? seat : owner;
                    best = gap < best ? gap : best;
                }

                groups[owner].Add(cell);
            }

            return Array.ConvertAll(groups, group => group.ToArray());
        }

        private static Vector2[] Seeds(WarGrid grid, int[] cells, int count)
        {
            Vector2 middle = Vector2.zero;
            foreach (int cell in cells)
            {
                middle += grid.Center(cell) / cells.Length;
            }

            var seeds = new Vector2[count];
            var reach = new float[cells.Length];
            for (int index = 0; index < cells.Length; index++)
            {
                reach[index] = (grid.Center(cells[index]) - middle).sqrMagnitude;
            }

            for (int seed = 0; seed < count; seed++)
            {
                seeds[seed] = grid.Center(cells[Farthest(reach)]);
                for (int index = 0; index < cells.Length; index++)
                {
                    float gap = (grid.Center(cells[index]) - seeds[seed]).sqrMagnitude;
                    reach[index] = seed == 0 ? gap : Mathf.Min(reach[index], gap);
                }
            }

            return seeds;
        }

        private static int Farthest(float[] reach)
        {
            int best = 0;
            for (int index = 1; index < reach.Length; index++)
            {
                best = reach[index] > reach[best] ? index : best;
            }

            return best;
        }

        private static void Assign(WarGrid grid, int[] cells, Vector2[] centers, int[] owner)
        {
            for (int index = 0; index < cells.Length; index++)
            {
                Vector2 point = grid.Center(cells[index]);
                float best = float.MaxValue;
                for (int seat = 0; seat < centers.Length; seat++)
                {
                    float gap = (centers[seat] - point).sqrMagnitude;
                    if (gap < best)
                    {
                        best = gap;
                        owner[index] = seat;
                    }
                }
            }
        }

        private static void Recenter(WarGrid grid, int[] cells, Vector2[] centers, int[] owner)
        {
            var sums = new Vector2[centers.Length];
            var counts = new int[centers.Length];
            for (int index = 0; index < cells.Length; index++)
            {
                sums[owner[index]] += grid.Center(cells[index]);
                counts[owner[index]]++;
            }

            for (int seat = 0; seat < centers.Length; seat++)
            {
                centers[seat] = counts[seat] > 0 ? sums[seat] / counts[seat] : centers[seat];
            }
        }
    }
}
