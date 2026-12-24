using System;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarGrid
    {
        private readonly ushort[] _country;
        private readonly int[] _starts;
        private readonly int[] _cells;

        public WarGrid(Color32[] ids, int width, int height)
        {
            Width = width;
            Height = height;
            CellSize = WorldMap25D.MapWidth / width;
            _country = new ushort[ids.Length];
            for (int cell = 0; cell < ids.Length; cell++)
            {
                _country[cell] = (ushort)(ids[cell].r + ids[cell].g * 256);
            }

            _starts = Offsets(_country);
            _cells = Bucket(_country, _starts);
        }

        public int Width { get; }
        public int Height { get; }
        public float CellSize { get; }

        public static WarGrid FromTexture(Texture2D ids)
        {
            return ids != null && ids.isReadable ? new WarGrid(ids.GetPixels32(), ids.width, ids.height) : null;
        }

        public int CountryAt(int cell) => _country[cell];

        public int[] CellsOf(int country)
        {
            if (country <= 0 || country + 1 >= _starts.Length)
            {
                return Array.Empty<int>();
            }

            var found = new int[_starts[country + 1] - _starts[country]];
            Array.Copy(_cells, _starts[country], found, 0, found.Length);
            return found;
        }

        public Vector2 Center(int cell)
        {
            return new Vector2(
                ((cell % Width + 0.5f) / Width - 0.5f) * WorldMap25D.MapWidth,
                ((cell / Width + 0.5f) / Height - 0.5f) * WorldMap25D.MapHeight
            );
        }

        public int CellAt(Vector2 point)
        {
            int col = Mathf.Clamp(Mathf.FloorToInt((point.x / WorldMap25D.MapWidth + 0.5f) * Width), 0, Width - 1);
            int row = Mathf.Clamp(Mathf.FloorToInt((point.y / WorldMap25D.MapHeight + 0.5f) * Height), 0, Height - 1);
            return row * Width + col;
        }

        public int Shift(int cell, int cols, int rows)
        {
            int col = cell % Width + cols;
            int row = cell / Width + rows;
            return col < 0 || row < 0 || col >= Width || row >= Height ? -1 : row * Width + col;
        }

        private static int[] Offsets(ushort[] country)
        {
            int top = 0;
            foreach (ushort index in country)
            {
                top = Mathf.Max(top, index);
            }

            var starts = new int[top + 2];
            foreach (ushort index in country)
            {
                starts[index + 1]++;
            }

            for (int index = 1; index < starts.Length; index++)
            {
                starts[index] += starts[index - 1];
            }

            return starts;
        }

        private static int[] Bucket(ushort[] country, int[] starts)
        {
            var next = (int[])starts.Clone();
            var cells = new int[country.Length];
            for (int cell = 0; cell < country.Length; cell++)
            {
                cells[next[country[cell]]++] = cell;
            }

            return cells;
        }
    }
}
