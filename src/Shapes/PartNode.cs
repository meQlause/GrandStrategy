using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class PartNode
    {
        private const string Order = "i";
        private const string Share = "k";
        private const int MostCopies = 400;

        private readonly PartFrame _frame;
        private readonly IShapeOp? _shape;
        private readonly IReadOnlyList<PartNode> _children;

        public PartNode(PartFrame frame, IShapeOp? shape, IReadOnlyList<PartNode> children)
        {
            _frame = frame;
            _shape = shape;
            _children = children;
        }

        public void Build(ShapeBrush brush)
        {
            if (brush.Detail > _frame.Detail || brush.Read(_frame.When) <= 0f)
            {
                return;
            }

            int count = Math.Clamp((int)MathF.Round(brush.Read(_frame.Count)), 0, MostCopies);
            for (int index = 0; index < count; index++)
            {
                ShapeScope scope = ScopeAt(brush, index, count);
                Place(brush, scope, false);
                if (_frame.IsMirrored)
                {
                    Place(brush, scope, true);
                }
            }
        }

        private static Vector3 PointOf(Formula[] values, ShapeScope scope)
        {
            int last = values.Length - 1;
            float across = values[0].Read(scope);
            float along = values[Math.Min(1, last)].Read(scope);
            return new Vector3(across, along, values[Math.Min(2, last)].Read(scope));
        }

        private static Matrix4x4 Turn(Formula[] turn, ShapeScope scope)
        {
            const float ToRadians = MathF.PI / 180f;
            return Matrix4x4.CreateRotationX(turn[0].Read(scope) * ToRadians)
                * Matrix4x4.CreateRotationY(turn[1].Read(scope) * ToRadians)
                * Matrix4x4.CreateRotationZ(turn[2].Read(scope) * ToRadians);
        }

        private ShapeScope ScopeAt(ShapeBrush brush, int index, int count)
        {
            ShapeScope scope = brush.Scope.Child();
            if (_frame.IsRow)
            {
                scope.Set(Order, index);
                scope.Set(Share, count > 1 ? (float)index / (count - 1) : 0f);
            }

            foreach (KeyValuePair<string, Formula> pair in _frame.Lets)
            {
                scope.Set(pair.Key, pair.Value.Read(scope));
            }

            return scope;
        }

        private void Place(ShapeBrush brush, ShapeScope scope, bool isOther)
        {
            Matrix4x4 local = Matrix4x4.CreateScale(PointOf(_frame.Size, scope));
            local *= Turn(_frame.Turn, scope);
            local *= Matrix4x4.CreateTranslation(PointOf(_frame.Place, scope));
            local *= isOther ? Matrix4x4.CreateScale(1f, -1f, 1f) : Matrix4x4.Identity;
            ShapeBrush child = brush.Child(scope, local);
            child.Skin = _frame.Skin.Over(brush.Skin, scope);
            _shape?.Build(child);
            foreach (PartNode node in _children)
            {
                node.Build(child);
            }
        }
    }
}
