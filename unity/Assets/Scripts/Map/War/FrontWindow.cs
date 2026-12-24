using System;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FrontWindow
    {
        private const int Margin = 4;

        private readonly WarGrid _grid;
        private readonly int _left;
        private readonly int _bottom;
        private readonly float[] _values;
        private readonly bool[] _isLand;

        public FrontWindow(WarGrid grid, int[] cells)
        {
            _grid = grid;
            int right = 0;
            int top = 0;
            _left = grid.Width;
            _bottom = grid.Height;
            foreach (int cell in cells)
            {
                _left = Math.Min(_left, cell % grid.Width);
                right = Math.Max(right, cell % grid.Width);
                _bottom = Math.Min(_bottom, cell / grid.Width);
                top = Math.Max(top, cell / grid.Width);
            }

            _left = Math.Max(0, _left - Margin);
            _bottom = Math.Max(0, _bottom - Margin);
            Cols = Math.Min(grid.Width - 1, right + Margin) - _left + 1;
            Rows = Math.Min(grid.Height - 1, top + Margin) - _bottom + 1;
            _values = new float[Cols * Rows];
            _isLand = new bool[Cols * Rows];
        }

        public int Cols { get; }
        public int Rows { get; }

        public int CellAt(int slot) => (_bottom + slot / Cols) * _grid.Width + _left + slot % Cols;

        public float Value(int slot) => _values[slot];

        public bool IsLand(int slot) => _isLand[slot];

        public Vector2 Center(int slot) => _grid.Center(CellAt(slot));

        public void Put(int cell, float value)
        {
            int slot = SlotOf(cell);
            if (slot >= 0)
            {
                _values[slot] = value;
                _isLand[slot] = true;
            }
        }

        public float[] Read(int[] cells) => Array.ConvertAll(cells, cell => _values[SlotOf(cell)]);

        public float Sample(Vector2 point)
        {
            Vector2 first = _grid.Center(CellAt(0));
            float across = Mathf.Clamp((point.x - first.x) / _grid.CellSize, 0f, Cols - 1.001f);
            float along = Mathf.Clamp((point.y - first.y) / _grid.CellSize, 0f, Rows - 1.001f);
            int slot = (int)along * Cols + (int)across;
            float mix = across - (int)across;
            float low = Mathf.Lerp(_values[slot], _values[slot + 1], mix);
            float high = Mathf.Lerp(_values[slot + Cols], _values[slot + Cols + 1], mix);
            return Mathf.Lerp(low, high, along - (int)along);
        }

        public void Smooth(int passes)
        {
            var source = new float[_values.Length];
            for (int pass = 0; pass < passes; pass++)
            {
                Array.Copy(_values, source, source.Length);
                for (int slot = 0; slot < source.Length; slot++)
                {
                    _values[slot] = _isLand[slot] ? Average(source, slot, 2f) : source[slot];
                }
            }
        }

        public void Spread(int passes)
        {
            var isFilled = (bool[])_isLand.Clone();
            for (int pass = 0; pass < passes; pass++)
            {
                var before = (bool[])isFilled.Clone();
                for (int slot = 0; slot < _values.Length; slot++)
                {
                    if (!before[slot] && Neighbour(before, slot, out float value))
                    {
                        _values[slot] = value;
                        isFilled[slot] = true;
                    }
                }
            }
        }

        private bool Neighbour(bool[] isFilled, int slot, out float value)
        {
            float sum = 0f;
            int count = 0;
            for (int side = 0; side < 9; side++)
            {
                int next = Next(slot, side);
                if (next >= 0 && isFilled[next])
                {
                    sum += _values[next];
                    count++;
                }
            }

            value = count > 0 ? sum / count : 0f;
            return count > 0;
        }

        private float Average(float[] source, int slot, float weight)
        {
            float sum = source[slot] * weight;
            for (int side = 0; side < 9; side++)
            {
                int next = Next(slot, side);
                if (next >= 0 && next != slot && _isLand[next])
                {
                    sum += source[next];
                    weight++;
                }
            }

            return sum / weight;
        }

        private int Next(int slot, int side)
        {
            int col = slot % Cols + side % 3 - 1;
            int row = slot / Cols + side / 3 - 1;
            return col < 0 || row < 0 || col >= Cols || row >= Rows ? -1 : row * Cols + col;
        }

        private int SlotOf(int cell)
        {
            int col = cell % _grid.Width - _left;
            int row = cell / _grid.Width - _bottom;
            return col < 0 || row < 0 || col >= Cols || row >= Rows ? -1 : row * Cols + col;
        }
    }
}
