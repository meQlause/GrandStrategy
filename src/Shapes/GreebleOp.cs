using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class GreebleOp : IShapeOp
    {
        private readonly Formula[] _area;
        private readonly Formula[] _size;
        private readonly Formula _count;
        private readonly Formula _key;

        public GreebleOp(Formula[] area, Formula[] size, Formula count, Formula key)
        {
            _area = area;
            _size = size;
            _count = count;
            _key = key;
        }

        public void Build(ShapeBrush brush)
        {
            int count = (int)brush.Read(_count);
            float key = brush.Read(_key) * 100f;
            float[] area = Array.ConvertAll(_area, brush.Read);
            float[] size = Array.ConvertAll(_size, brush.Read);
            for (int index = 0; index < count; index++)
            {
                float seat = key + (index * 5f);
                var half = new Vector2(Between(brush, seat, size), Between(brush, seat + 1f, size)) * 0.5f;
                float across = area[0] + half.X + ((area[1] - area[0] - (half.X * 2f)) * brush.Scope.Random(seat + 2f));
                float along = area[2] + half.Y + ((area[3] - area[2] - (half.Y * 2f)) * brush.Scope.Random(seat + 3f));
                float height = size[2] * (0.35f + (0.65f * brush.Scope.Random(seat + 4f)));
                Block(brush, new Vector2(across, along), half, height);
            }
        }

        private static float Between(ShapeBrush brush, float key, float[] size)
        {
            return size[0] + ((size[1] - size[0]) * brush.Scope.Random(key));
        }

        private static void Block(ShapeBrush brush, Vector2 middle, Vector2 half, float height)
        {
            List<Vector3> lower = Ring(middle, half, 0f);
            List<Vector3> upper = Ring(middle, half * 0.9f, height);
            brush.Soup.Strip(lower, upper, true, brush.Skin);
            brush.Soup.Fan(lower, false, brush.Skin);
            brush.Soup.Fan(upper, true, brush.Skin.AsEdge());
            brush.Commit(ShapeBrush.Crisp);
        }

        private static List<Vector3> Ring(Vector2 middle, Vector2 half, float height)
        {
            return new List<Vector3>
            {
                new Vector3(middle.X - half.X, middle.Y - half.Y, height),
                new Vector3(middle.X + half.X, middle.Y - half.Y, height),
                new Vector3(middle.X + half.X, middle.Y + half.Y, height),
                new Vector3(middle.X - half.X, middle.Y + half.Y, height),
            };
        }
    }
}
