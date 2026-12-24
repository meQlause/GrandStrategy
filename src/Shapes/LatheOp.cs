using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class LatheOp : IShapeOp
    {
        private readonly IReadOnlyList<Formula[]> _profile;
        private readonly Formula _sides;
        private readonly Formula _turn;

        public LatheOp(IReadOnlyList<Formula[]> profile, Formula sides, Formula turn)
        {
            _profile = profile;
            _sides = sides;
            _turn = turn;
        }

        public void Build(ShapeBrush brush)
        {
            int sides = brush.Sides(_sides);
            float turn = brush.Read(_turn) * MathF.PI / 180f;
            var rings = new List<List<Vector3>>(_profile.Count);
            foreach (float[] row in brush.Rows(_profile))
            {
                var ring = new List<Vector3>(sides);
                for (int index = 0; index < sides; index++)
                {
                    float angle = turn + (index * 2f * MathF.PI / sides);
                    ring.Add(new Vector3(MathF.Cos(angle) * row[0], MathF.Sin(angle) * row[0], row[1]));
                }

                rings.Add(ring);
            }

            RingSkin.Build(brush, rings, false, ShapeBrush.Round);
        }
    }
}
