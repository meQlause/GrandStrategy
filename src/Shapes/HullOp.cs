using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class HullOp : IShapeOp
    {
        private readonly IReadOnlyList<Formula[]> _rings;
        private readonly Formula _smooth;

        public HullOp(IReadOnlyList<Formula[]> rings, Formula smooth)
        {
            _smooth = smooth;
            _rings = rings;
        }

        public void Build(ShapeBrush brush)
        {
            var rings = new List<List<Vector3>>(_rings.Count);
            foreach (float[] row in brush.Rows(_rings))
            {
                rings.Add(RingOf(row));
            }

            RingSkin.Build(brush, rings, false, brush.Read(_smooth));
        }

        private static List<Vector3> RingOf(float[] row)
        {
            var ring = new List<Vector3>(row.Length);
            for (int index = 1; index < row.Length; index += 2)
            {
                ring.Add(new Vector3(row[0], row[index], row[index + 1]));
            }

            for (int index = row.Length - 2; index > 0; index -= 2)
            {
                ring.Add(new Vector3(row[0], -row[index], row[index + 1]));
            }

            return ring;
        }
    }
}
