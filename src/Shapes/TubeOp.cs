using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class TubeOp : IShapeOp
    {
        private readonly TubePath _path;
        private readonly Formula _sides;
        private readonly bool _isLoop;

        public TubeOp(TubePath path, Formula sides, bool isLoop)
        {
            _path = path;
            _sides = sides;
            _isLoop = isLoop;
        }

        public void Build(ShapeBrush brush)
        {
            int sides = brush.Sides(_sides);
            List<float[]> points = _path.Read(brush);
            Vector3 side = Vector3.Zero;
            var rings = new List<List<Vector3>>(points.Count);
            for (int index = 0; index < points.Count; index++)
            {
                Vector3 way = WayAt(points, index);
                Vector3 kept = side - (way * Vector3.Dot(side, way));
                side = Vector3.Normalize(kept.LengthSquared() > 1e-6f ? kept : Across(way));
                rings.Add(RingAt(points[index], side, Vector3.Cross(way, side), sides));
            }

            RingSkin.Build(brush, rings, _isLoop, ShapeBrush.Round);
        }

        private static List<Vector3> RingAt(float[] point, Vector3 side, Vector3 above, int sides)
        {
            var ring = new List<Vector3>(sides);
            for (int index = 0; index < sides; index++)
            {
                float angle = (index + 0.5f) * 2f * MathF.PI / sides;
                Vector3 offset = (side * MathF.Cos(angle)) + (above * MathF.Sin(angle));
                ring.Add(PlaceOf(point) + (offset * point[3]));
            }

            return ring;
        }

        private static Vector3 Across(Vector3 way)
        {
            Vector3 helper = MathF.Abs(way.Z) < 0.9f ? Vector3.UnitZ : Vector3.UnitX;
            return Vector3.Cross(helper, way);
        }

        private static Vector3 PlaceOf(float[] point) => new Vector3(point[0], point[1], point[2]);

        private Vector3 WayAt(List<float[]> points, int index)
        {
            int last = points.Count - 1;
            int first = _isLoop ? last : 0;
            int before = index > 0 ? index - 1 : first;
            int after = index < last ? index + 1 : last - first;
            Vector3 way = PlaceOf(points[after]) - PlaceOf(points[before]);
            return way.LengthSquared() > 1e-10f ? Vector3.Normalize(way) : Vector3.UnitZ;
        }
    }
}
