using System.Collections.Generic;

namespace GS.Unity.Map
{
    internal static class LandParts
    {
        public static int[] Largest(WarGrid grid, int[] cells)
        {
            var left = new HashSet<int>(cells);
            var best = new List<int>();
            foreach (int cell in cells)
            {
                if (best.Count >= left.Count)
                {
                    break;
                }

                if (left.Remove(cell))
                {
                    List<int> part = Grow(grid, cell, left);
                    best = part.Count > best.Count ? part : best;
                }
            }

            return best.ToArray();
        }

        private static List<int> Grow(WarGrid grid, int first, HashSet<int> left)
        {
            var part = new List<int> { first };
            for (int index = 0; index < part.Count; index++)
            {
                for (int side = 0; side < 9; side++)
                {
                    int next = grid.Shift(part[index], side % 3 - 1, side / 3 - 1);
                    if (left.Remove(next))
                    {
                        part.Add(next);
                    }
                }
            }

            return part;
        }
    }
}
