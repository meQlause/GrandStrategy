using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class VoxelGrid
    {
        private const int Resolution = 56;

        private readonly bool[] _full;
        private readonly Vector3 _origin;
        private readonly int _wide;
        private readonly int _deep;
        private readonly int _high;

        public VoxelGrid(IReadOnlyList<ShapeVertex> vertices, IReadOnlyList<int> triangles)
        {
            var low = new Vector3(float.MaxValue);
            var high = new Vector3(float.MinValue);
            foreach (Vector3 place in vertices.Select(vertex => vertex.Position))
            {
                low = Vector3.Min(low, place);
                high = Vector3.Max(high, place);
            }

            Vector3 size = vertices.Count > 0 ? high - low : Vector3.One;
            Cell = MathF.Max(MathF.Max(size.X, MathF.Max(size.Y, size.Z)) / Resolution, 1e-5f);
            _origin = low;
            _wide = (int)(size.X / Cell) + 1;
            _deep = (int)(size.Y / Cell) + 1;
            _high = (int)(size.Z / Cell) + 1;
            _full = new bool[_wide * _deep * _high];
            for (int index = 0; index < triangles.Count; index += 3)
            {
                Vector3 first = vertices[triangles[index]].Position;
                Vector3 second = vertices[triangles[index + 1]].Position;
                Fill(first, second, vertices[triangles[index + 2]].Position);
            }
        }

        public float Cell { get; }

        public bool IsFull(Vector3 place)
        {
            int index = IndexOf(place);
            return index >= 0 && _full[index];
        }

        private int IndexOf(Vector3 place)
        {
            Vector3 local = (place - _origin) / Cell;
            if (local.X < 0f || local.Y < 0f || local.Z < 0f)
            {
                return -1;
            }

            int across = (int)local.X;
            int along = (int)local.Y;
            int above = (int)local.Z;
            bool isInside = across < _wide && along < _deep && above < _high;
            return isInside ? across + (_wide * (along + (_deep * above))) : -1;
        }

        private void Fill(Vector3 first, Vector3 second, Vector3 third)
        {
            float longest = MathF.Max(Vector3.Distance(first, second), Vector3.Distance(first, third));
            longest = MathF.Max(longest, Vector3.Distance(second, third));
            int steps = Math.Clamp((int)MathF.Ceiling(longest / (Cell * 0.8f)), 1, Resolution * 2);
            for (int outer = 0; outer <= steps; outer++)
            {
                for (int inner = 0; inner <= steps - outer; inner++)
                {
                    float right = (float)outer / steps;
                    float above = (float)inner / steps;
                    Vector3 place = first + ((second - first) * right) + ((third - first) * above);
                    int index = IndexOf(place);
                    if (index >= 0)
                    {
                        _full[index] = true;
                    }
                }
            }
        }
    }
}
