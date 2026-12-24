using System;
using System.Collections.Generic;

namespace GS.Shapes
{
    internal sealed class TubePath
    {
        private const string Travel = "u";

        private readonly IReadOnlyList<Formula[]> _points;
        private readonly Formula _radius;
        private readonly Formula _steps;

        public TubePath(IReadOnlyList<Formula[]> points, Formula radius, Formula steps)
        {
            _points = points;
            _radius = radius;
            _steps = steps;
        }

        public List<float[]> Read(ShapeBrush brush)
        {
            int steps = (int)brush.Read(_steps);
            int fewer = brush.Detail == 0 ? steps : Math.Max(steps / 2, 3);
            return steps > 0 ? Curve(brush, fewer) : Corners(brush);
        }

        private static float[] Widen(float[] row, float radius) => new[] { row[0], row[1], row[2], radius };

        private List<float[]> Corners(ShapeBrush brush)
        {
            float radius = brush.Read(_radius);
            return brush.Rows(_points).ConvertAll(row => row.Length > 3 ? row : Widen(row, radius));
        }

        private List<float[]> Curve(ShapeBrush brush, int steps)
        {
            var points = new List<float[]>(steps + 1);
            ShapeScope scope = brush.Scope.Child();
            Formula[] row = _points[0];
            for (int step = 0; step <= steps; step++)
            {
                scope.Set(Travel, (float)step / steps);
                float radius = row.Length > 3 ? row[3].Read(scope) : _radius.Read(scope);
                points.Add(new[] { row[0].Read(scope), row[1].Read(scope), row[2].Read(scope), radius });
            }

            return points;
        }
    }
}
