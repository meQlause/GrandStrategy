using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class LoftOp : IShapeOp
    {
        private readonly IReadOnlyList<Formula[]> _rings;
        private readonly Formula _sides;

        public LoftOp(IReadOnlyList<Formula[]> rings, Formula sides)
        {
            _rings = rings;
            _sides = sides;
        }

        public void Build(ShapeBrush brush)
        {
            int sides = brush.Sides(_sides);
            var rings = new List<List<Vector3>>(_rings.Count);
            foreach (float[] row in brush.Rows(_rings))
            {
                rings.Add(RingOf(row, sides));
            }

            RingSkin.Build(brush, rings, false, ShapeBrush.Round);
        }

        private static List<Vector3> RingOf(float[] row, int sides)
        {
            float power = row.Length > 5 ? row[5] : 2f;
            float below = row.Length > 4 ? row[4] : row[3];
            var ring = new List<Vector3>(sides);
            for (int index = 0; index < sides; index++)
            {
                float angle = (index + 0.5f) * 2f * MathF.PI / sides;
                float across = Rounded(MathF.Cos(angle), power) * row[2];
                float height = Rounded(MathF.Sin(angle), power);
                ring.Add(new Vector3(row[0], across, row[1] + (height * (height > 0f ? row[3] : below))));
            }

            return ring;
        }

        private static float Rounded(float value, float power)
        {
            return MathF.Sign(value) * MathF.Pow(MathF.Abs(value), 2f / power);
        }
    }
}
