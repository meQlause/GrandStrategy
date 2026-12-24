using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class RoutePlanner
    {
        private const int Size = 72;
        private const int Pad = 6;
        private const int SnapReach = 12;
        private const int Smoothing = 5;
        private const float Neutral = 7f;

        private readonly WarGrid _grid;
        private readonly CellHeap _heap = new CellHeap();
        private readonly float[] _costs = new float[Size * Size];
        private readonly float[] _reach = new float[Size * Size];
        private readonly int[] _from = new int[Size * Size];
        private Vector2 _corner;
        private float _step;

        public RoutePlanner(WarGrid grid)
        {
            _grid = grid;
        }

        public bool Find((Vector2 Start, Vector2 End) trip, Func<int, bool> isHome, bool isSea, WarLine route)
        {
            Frame(trip.Start, trip.End);
            Classify(isHome, isSea);
            int start = Snap(trip.Start);
            int end = Snap(trip.End);
            route.Clear();
            if (start < 0 || end < 0 || !Search(start, end))
            {
                return false;
            }

            route.Add(trip.End);
            for (int node = _from[end]; node >= 0 && node != start; node = _from[node])
            {
                route.Add(Place(node));
            }

            route.Add(trip.Start);
            route.Reverse();
            route.Finish(Smoothing);
            return route.Length > 0f;
        }

        private void Frame(Vector2 start, Vector2 end)
        {
            float span = Mathf.Max(Mathf.Abs(start.x - end.x), Mathf.Abs(start.y - end.y));
            _step = Mathf.Max(_grid.CellSize, span / (Size - Pad * 4));
            _corner = (start + end) * 0.5f - Vector2.one * (_step * Size * 0.5f);
        }

        private Vector2 Place(int node) =>
            _corner + new Vector2(node % Size + 0.5f, node / Size + 0.5f) * _step;

        private void Classify(Func<int, bool> isHome, bool isSea)
        {
            for (int node = 0; node < _costs.Length; node++)
            {
                int cell = _grid.CellAt(Place(node));
                bool isLand = _grid.CountryAt(cell) != 0;
                float home = isSea || isHome(cell) ? 1f : Neutral;
                _costs[node] = isLand != isSea ? home : 0f;
            }

            for (int node = 0; node < _costs.Length; node++)
            {
                _costs[node] += _costs[node] > 0f && TouchesEdge(node) ? 2f : 0f;
            }
        }

        private bool TouchesEdge(int node)
        {
            for (int side = 1; side < 9; side += 2)
            {
                int next = Next(node, side);
                if (next < 0 || _costs[next] <= 0f)
                {
                    return true;
                }
            }

            return false;
        }

        private int Snap(Vector2 point)
        {
            Vector2 local = (point - _corner) / _step;
            int node = Mathf.Clamp((int)local.y, 0, Size - 1) * Size + Mathf.Clamp((int)local.x, 0, Size - 1);
            int best = _costs[node] > 0f ? node : -1;
            float shortest = SnapReach * _step;
            for (int other = 0; best != node && other < _costs.Length; other++)
            {
                float gap = Vector2.Distance(Place(other), point);
                if (_costs[other] > 0f && gap < shortest)
                {
                    shortest = gap;
                    best = other;
                }
            }

            return best;
        }

        private bool Search(int start, int end)
        {
            for (int node = 0; node < _reach.Length; node++)
            {
                _reach[node] = float.MaxValue;
                _from[node] = -1;
            }

            _heap.Clear();
            _reach[start] = 0f;
            _heap.Push(start, 0f);
            while (_heap.Count > 0)
            {
                int node = _heap.Pop(out float _);
                if (node == end)
                {
                    return true;
                }

                for (int side = 0; side < 9; side++)
                {
                    Visit(node, Next(node, side), end);
                }
            }

            return false;
        }

        private void Visit(int node, int next, int end)
        {
            if (next < 0 || next == node || _costs[next] <= 0f)
            {
                return;
            }

            float gap = Vector2.Distance(Place(node), Place(next)) / _step;
            float reach = _reach[node] + gap * _costs[next];
            if (reach < _reach[next])
            {
                _reach[next] = reach;
                _from[next] = node;
                _heap.Push(next, reach + Vector2.Distance(Place(next), Place(end)) / _step);
            }
        }

        private static int Next(int node, int side)
        {
            int col = node % Size + side % 3 - 1;
            int row = node / Size + side / 3 - 1;
            return col < 0 || row < 0 || col >= Size || row >= Size ? -1 : row * Size + col;
        }
    }
}
