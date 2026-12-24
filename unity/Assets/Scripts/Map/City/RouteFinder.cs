using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class RouteFinder
    {
        private const int Sides = 16;
        private const float Blocked = 1e9f;
        private const int RoughSalt = 3;

        private static readonly int[] StepX = { 1, -1, 0, 0, 1, 1, -1, -1, 2, 2, -2, -2, 1, -1, 1, -1 };
        private static readonly int[] StepY = { 0, 0, 1, -1, 1, -1, 1, -1, 1, -1, 1, -1, 2, 2, -2, -2 };

        private readonly ICityGround _ground;
        private readonly CityRouteConfig _config;
        private Vector2 _corner;
        private int _width;
        private int _height;

        public RouteFinder(ICityGround ground, CityRouteConfig config)
        {
            _ground = ground;
            _config = config;
        }

        public List<Vector2> Find(Vector2 start, Vector2 end)
        {
            Frame(start, end);
            float[] cost = Costs();
            int[] previous = Search(CellOf(start), CellOf(end), cost);
            var line = new List<Vector2>();
            for (int cell = CellOf(end); cell >= 0; cell = previous[cell])
            {
                line.Add(SpotOf(cell));
            }

            line.Reverse();
            line[0] = start;
            line[line.Count - 1] = end;
            return line.Count < 2 ? line : CityLine.Resample(CityLine.Smooth(line, _config.smooth), _config.sample);
        }

        private void Frame(Vector2 start, Vector2 end)
        {
            var pad = new Vector2(_config.margin, _config.margin);
            _corner = Vector2.Min(start, end) - pad;
            Vector2 size = Vector2.Max(start, end) + pad - _corner;
            _width = Mathf.CeilToInt(size.x / _config.cell);
            _height = Mathf.CeilToInt(size.y / _config.cell);
        }

        private float[] Costs()
        {
            var cost = new float[_width * _height];
            for (int cell = 0; cell < cost.Length; cell++)
            {
                Vector2 spot = SpotOf(cell);
                if (_ground.CoastAt(spot) < _config.shore)
                {
                    cost[cell] = _config.sea;
                    continue;
                }

                float steep = CitySlope.SteepAt(_ground, spot);
                float rough = CityHash.Noise(spot * _config.roughScale, RoughSalt) - 0.5f;
                float climb = 1f + (_config.steep * steep * steep) + (_config.slope * steep);
                cost[cell] = climb * (1f + (rough * _config.rough));
            }

            return cost;
        }

        private int[] Search(int start, int end, float[] cost)
        {
            var best = new float[cost.Length];
            var previous = new int[cost.Length];
            Array.Fill(best, Blocked);
            Array.Fill(previous, -1);
            var queue = new CityQueue<int>();
            best[start] = 0f;
            queue.Push(start, 0f);
            while (queue.TryPop(out int cell, out float reached) && cell != end)
            {
                if (reached > best[cell])
                {
                    continue;
                }

                for (int side = 0; side < Sides; side++)
                {
                    int next = Shift(cell, side);
                    float length = Mathf.Sqrt((StepX[side] * StepX[side]) + (StepY[side] * StepY[side]));
                    float total = next < 0 ? Blocked : reached + (length * 0.5f * (cost[cell] + cost[next]));
                    if (next >= 0 && total < best[next])
                    {
                        best[next] = total;
                        previous[next] = cell;
                        queue.Push(next, total);
                    }
                }
            }

            return previous;
        }

        private int Shift(int cell, int side)
        {
            int col = (cell % _width) + StepX[side];
            int row = (cell / _width) + StepY[side];
            return col < 0 || row < 0 || col >= _width || row >= _height ? -1 : (row * _width) + col;
        }

        private int CellOf(Vector2 spot)
        {
            int col = Mathf.Clamp((int)((spot.x - _corner.x) / _config.cell), 0, _width - 1);
            int row = Mathf.Clamp((int)((spot.y - _corner.y) / _config.cell), 0, _height - 1);
            return (row * _width) + col;
        }

        private Vector2 SpotOf(int cell)
        {
            return _corner + (new Vector2((cell % _width) + 0.5f, (cell / _width) + 0.5f) * _config.cell);
        }
    }
}
