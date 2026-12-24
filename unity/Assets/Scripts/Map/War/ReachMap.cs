using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ReachMap
    {
        private const float Diagonal = 1.41421f;
        private const float WaterFactor = 1.6f;
        private const float EdgeInset = 0.02f;

        private readonly WarGrid _grid;
        private readonly Func<Vector2, float> _heightOf;
        private readonly WarGroundConfig _config;
        private readonly CellHeap _heap = new CellHeap();
        private readonly int[] _slots;

        public ReachMap(WarGrid grid, Func<Vector2, float> heightOf, WarGroundConfig config)
        {
            _grid = grid;
            _slots = new int[grid.Width * grid.Height];
            _heightOf = heightOf;
            _config = config;
        }

        public float[] Measure(int[] cells, List<int> seeds)
        {
            var costs = new float[cells.Length];
            var reach = new float[cells.Length];
            for (int slot = 0; slot < cells.Length; slot++)
            {
                _slots[cells[slot]] = slot + 1;
                costs[slot] = CostOf(_grid.Center(cells[slot]));
                reach[slot] = float.MaxValue;
            }

            _heap.Clear();
            foreach (int seed in seeds)
            {
                reach[_slots[seed] - 1] = 0f;
                _heap.Push(seed, 0f);
            }

            Flood(costs, reach);
            FillIslands(cells, reach, _grid.Center(seeds[0]));
            Array.ForEach(cells, cell => _slots[cell] = 0);
            return Normalize(reach);
        }

        private static float[] Normalize(float[] reach)
        {
            float top = Mathf.Max(0.001f, Mathf.Max(reach));
            for (int slot = 0; slot < reach.Length; slot++)
            {
                reach[slot] = EdgeInset + (1f - 2f * EdgeInset) * reach[slot] / top;
            }

            return reach;
        }

        private void Flood(float[] costs, float[] reach)
        {
            while (_heap.Count > 0)
            {
                int cell = _heap.Pop(out float key);
                int slot = _slots[cell] - 1;
                if (key > reach[slot])
                {
                    continue;
                }

                for (int side = 0; side < 9; side++)
                {
                    int next = _grid.Shift(cell, side % 3 - 1, side / 3 - 1);
                    int other = next >= 0 && next != cell ? _slots[next] - 1 : -1;
                    if (other >= 0)
                    {
                        float step = side % 2 == 0 ? Diagonal : 1f;
                        Relax(next, other, key + step * (costs[slot] + costs[other]) * 0.5f, reach);
                    }
                }
            }
        }

        private void Relax(int cell, int slot, float value, float[] reach)
        {
            if (value < reach[slot])
            {
                reach[slot] = value;
                _heap.Push(cell, value);
            }
        }

        private void FillIslands(int[] cells, float[] reach, Vector2 entry)
        {
            for (int slot = 0; slot < cells.Length; slot++)
            {
                if (reach[slot] >= float.MaxValue)
                {
                    float gap = Vector2.Distance(_grid.Center(cells[slot]), entry) / _grid.CellSize;
                    reach[slot] = gap * WaterFactor;
                }
            }
        }

        private float CostOf(Vector2 point)
        {
            float climb = Mathf.Max(0f, _heightOf(point)) / WorldMap25D.MaxLandY * _config.climbCost;
            float scale = _config.noisePerUnit;
            float noise = WarNoise.Sample(point.x * scale, point.y * scale, 5) * 2f - 1f;
            return Mathf.Clamp(1f + climb + noise * _config.noiseCost, _config.costMin, _config.costMax);
        }
    }
}
