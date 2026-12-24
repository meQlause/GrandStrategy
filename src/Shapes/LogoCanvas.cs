using System;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class LogoCanvas
    {
        private const float Nothing = float.MinValue;

        private readonly float[] _near;
        private readonly float[] _tone;

        public LogoCanvas(int size)
        {
            Size = size;
            _near = new float[size * size];
            _tone = new float[size * size];
            Array.Fill(_near, Nothing);
        }

        public int Size { get; }

        public bool IsDrawn(int column, int row) => IsInside(column, row) && Near(column, row) > Nothing;

        public float Near(int column, int row) => _near[(row * Size) + column];

        public float Tone(int column, int row) => _tone[(row * Size) + column];

        public void Triangle(LogoPoint first, LogoPoint second, LogoPoint third)
        {
            float area = Outline.Cross(second.Flat - first.Flat, third.Flat - first.Flat);
            if (area <= 1e-6f)
            {
                return;
            }

            Vector2 low = Vector2.Min(first.Flat, Vector2.Min(second.Flat, third.Flat));
            Vector2 high = Vector2.Max(first.Flat, Vector2.Max(second.Flat, third.Flat));
            int lastRow = Math.Min((int)high.Y, Size - 1);
            int lastColumn = Math.Min((int)high.X, Size - 1);
            for (int row = Math.Max((int)low.Y, 0); row <= lastRow; row++)
            {
                for (int column = Math.Max((int)low.X, 0); column <= lastColumn; column++)
                {
                    var spot = new Vector2(column + 0.5f, row + 0.5f);
                    float right = Outline.Cross(spot - first.Flat, third.Flat - first.Flat) / area;
                    float above = Outline.Cross(second.Flat - first.Flat, spot - first.Flat) / area;
                    if (right >= 0f && above >= 0f && right + above <= 1f)
                    {
                        Vector3 share = new Vector3(1f - right - above, right, above);
                        Plot((row * Size) + column, share, new[] { first, second, third });
                    }
                }
            }
        }

        private bool IsInside(int column, int row) => column >= 0 && row >= 0 && column < Size && row < Size;

        private void Plot(int index, Vector3 share, LogoPoint[] corners)
        {
            float near = (corners[0].Near * share.X) + (corners[1].Near * share.Y) + (corners[2].Near * share.Z);
            if (near > _near[index])
            {
                _near[index] = near;
                _tone[index] = (corners[0].Tone * share.X) + (corners[1].Tone * share.Y) + (corners[2].Tone * share.Z);
            }
        }
    }
}
