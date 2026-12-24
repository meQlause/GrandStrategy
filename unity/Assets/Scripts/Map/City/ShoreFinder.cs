using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class ShoreFinder
    {
        private const float Cell = 0.02f;
        private const int LeastPoints = 6;
        private const float ClosingGap = 1.8f;

        public static List<ShoreLine> Find(CityPlot plot)
        {
            Rect bounds = plot.Metro.Bounds;
            int width = Mathf.CeilToInt(bounds.width / Cell) + 1;
            float[] levels = new float[width * width];
            for (int cell = 0; cell < levels.Length; cell++)
            {
                levels[cell] = plot.Ground.CoastAt(SpotOf(bounds, width, cell)) - plot.Config.shore.level;
            }

            var spots = new Dictionary<int, Vector2>();
            var links = new Dictionary<int, List<int>>();
            for (int cell = 0; cell < levels.Length; cell++)
            {
                if (cell % width < width - 1 && cell / width < width - 1)
                {
                    Cross(new ShoreCell(bounds, width, cell), levels, spots, links);
                }
            }

            return Chain(spots, links).Select(line => Finish(line, plot)).ToList();
        }

        private static ShoreLine Finish(List<Vector2> line, CityPlot plot)
        {
            CityShoreConfig config = plot.Config.shore;
            return new ShoreLine(CityLine.Resample(CityLine.Smooth(line, config.smooth), config.sample));
        }

        private static Vector2 SpotOf(Rect bounds, int width, int cell)
        {
            return bounds.min + (new Vector2(cell % width, cell / width) * Cell);
        }

        private static void Cross(
            ShoreCell cell,
            float[] levels,
            Dictionary<int, Vector2> spots,
            Dictionary<int, List<int>> links
        )
        {
            int open = -1;
            for (int side = 0; side < 4; side++)
            {
                int start = cell.Corner(side);
                int end = cell.Corner(side + 1);
                if (levels[start] > 0f == levels[end] > 0f)
                {
                    continue;
                }

                int edge = (Mathf.Min(start, end) * 2) + (side % 2);
                float part = levels[start] / (levels[start] - levels[end]);
                spots[edge] = Vector2.Lerp(
                    SpotOf(cell.Bounds, cell.Width, start),
                    SpotOf(cell.Bounds, cell.Width, end),
                    part
                );
                if (open >= 0)
                {
                    Join(links, open, edge);
                    Join(links, edge, open);
                    open = -1;
                }
                else
                {
                    open = edge;
                }
            }
        }

        private static void Join(Dictionary<int, List<int>> links, int from, int target)
        {
            if (!links.TryGetValue(from, out List<int> list))
            {
                list = new List<int>();
                links[from] = list;
            }

            list.Add(target);
        }

        private static List<List<Vector2>> Chain(Dictionary<int, Vector2> spots, Dictionary<int, List<int>> links)
        {
            var lines = new List<List<Vector2>>();
            var seen = new HashSet<int>();
            foreach (int start in links.Keys.OrderBy(key => links[key].Count).ThenBy(key => key))
            {
                var line = new List<Vector2>();
                int current = start;
                while (current >= 0 && seen.Add(current))
                {
                    line.Add(spots[current]);
                    int next = links[current].FindIndex(item => !seen.Contains(item));
                    current = next < 0 ? -1 : links[current][next];
                }

                if (line.Count > LeastPoints)
                {
                    bool isRing = (line[line.Count - 1] - line[0]).magnitude < Cell * ClosingGap;
                    line.AddRange(isRing ? line.Take(1).ToList() : new List<Vector2>());
                    lines.Add(line);
                }
            }

            return lines;
        }

        private readonly struct ShoreCell
        {
            private readonly int _cell;

            public ShoreCell(Rect bounds, int width, int cell)
            {
                Bounds = bounds;
                Width = width;
                _cell = cell;
            }

            public Rect Bounds { get; }
            public int Width { get; }

            public int Corner(int side)
            {
                int turn = side % 4;
                int col = turn == 1 || turn == 2 ? 1 : 0;
                int row = turn >= 2 ? 1 : 0;
                return _cell + (row * Width) + col;
            }
        }
    }

    internal sealed class ShoreLine
    {
        public ShoreLine(List<Vector2> line)
        {
            Line = line;
        }

        public List<Vector2> Line { get; }
    }
}
