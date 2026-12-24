using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FrontFieldBuilder
    {
        private const int ShoreSamples = 320;
        private const int SmoothPasses = 2;
        private const int SpreadPasses = 2;
        private const float EdgeInset = 0.02f;

        private readonly WarGrid _grid;
        private readonly ProvinceLayout _layout;
        private readonly ReachMap _reach;
        private readonly LandMask _land;
        private readonly List<int> _held = new List<int>();
        private readonly bool[] _isHeld;

        public FrontFieldBuilder(WarGrid grid, ProvinceLayout layout, ReachMap reach, LandMask land)
        {
            _grid = grid;
            _isHeld = new bool[grid.Width * grid.Height];
            _layout = layout;
            _reach = reach;
            _land = land;
        }

        public FrontField Build(string goalId, IReadOnlyList<string> attackerHeld, IReadOnlyList<string> defenderHeld)
        {
            int[] cells = _layout.CellsOf(goalId);
            Collect(attackerHeld);
            if (cells.Length == 0 || _held.Count == 0)
            {
                return null;
            }

            int[] main = LandParts.Largest(_grid, cells);
            List<int> seeds = Contact(main);
            seeds = seeds.Count > 0 ? seeds : Contact(cells);
            bool isLanding = seeds.Count == 0;
            if (isLanding)
            {
                seeds.Add(Beach(main));
            }

            float[] depths = Normalize(_reach.Measure(cells, seeds));
            var window = new FrontWindow(_grid, cells);
            Fill(window, defenderHeld, 1f);
            Fill(window, attackerHeld, 0f);
            for (int slot = 0; slot < cells.Length; slot++)
            {
                window.Put(cells[slot], depths[slot]);
            }

            window.Smooth(SmoothPasses);
            window.Spread(SpreadPasses);
            Vector2 entry = _grid.Center(seeds[seeds.Count / 2]);
            return new FrontField(goalId, window, window.Read(cells), entry) { IsLanding = isLanding };
        }

        private void Collect(IReadOnlyList<string> provinces)
        {
            _held.ForEach(cell => _isHeld[cell] = false);
            _held.Clear();
            foreach (string province in provinces)
            {
                _held.AddRange(_layout.CellsOf(province));
            }

            _held.ForEach(cell => _isHeld[cell] = true);
        }

        private List<int> Contact(int[] cells)
        {
            var seeds = new List<int>();
            foreach (int cell in cells)
            {
                if (TouchesHeld(cell))
                {
                    seeds.Add(cell);
                }
            }

            return seeds;
        }

        private bool TouchesHeld(int cell)
        {
            for (int side = 0; side < 9; side++)
            {
                int next = _grid.Shift(cell, side % 3 - 1, side / 3 - 1);
                if (next >= 0 && _isHeld[next] && IsDry(cell, next))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsDry(int cell, int next)
        {
            Vector2 middle = (_grid.Center(cell) + _grid.Center(next)) * 0.5f;
            return _land.CoastDistance(middle.x, middle.y) > 0f;
        }

        private int Beach(int[] cells)
        {
            List<int> origin = Shore(_held);
            List<int> target = Shore(cells);
            int best = target[0];
            float shortest = float.MaxValue;
            foreach (int cell in target)
            {
                Vector2 point = _grid.Center(cell);
                foreach (int other in origin)
                {
                    float gap = (_grid.Center(other) - point).sqrMagnitude;
                    best = gap < shortest ? cell : best;
                    shortest = Mathf.Min(shortest, gap);
                }
            }

            return best;
        }

        private List<int> Shore(ICollection<int> cells)
        {
            var shore = new List<int>();
            foreach (int cell in cells)
            {
                if (IsShore(cell))
                {
                    shore.Add(cell);
                }
            }

            if (shore.Count == 0)
            {
                shore.AddRange(cells);
            }

            int stride = Math.Max(1, shore.Count / ShoreSamples);
            var thinned = new List<int>();
            for (int index = 0; index < shore.Count; index += stride)
            {
                thinned.Add(shore[index]);
            }

            return thinned;
        }

        private bool IsShore(int cell)
        {
            for (int side = 1; side < 9; side += 2)
            {
                int next = _grid.Shift(cell, side % 3 - 1, side / 3 - 1);
                if (next >= 0 && _grid.CountryAt(next) == 0)
                {
                    return true;
                }
            }

            return false;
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

        private void Fill(FrontWindow window, IReadOnlyList<string> provinces, float value)
        {
            foreach (string province in provinces)
            {
                foreach (int cell in _layout.CellsOf(province))
                {
                    window.Put(cell, value);
                }
            }
        }
    }
}
