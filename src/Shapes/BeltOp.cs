using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class BeltOp : IShapeOp
    {
        private const int Around = 16;

        private readonly IReadOnlyList<Formula[]> _wheels;
        private readonly BeltSpec _spec;

        public BeltOp(IReadOnlyList<Formula[]> wheels, BeltSpec spec)
        {
            _wheels = wheels;
            _spec = spec;
        }

        public void Build(ShapeBrush brush)
        {
            List<float[]> wheels = brush.Rows(_wheels);
            float thick = brush.Read(_spec.Thick);
            int links = brush.Detail == 0 ? (int)brush.Read(_spec.Links) * 2 : 0;
            List<Vector2> path = WrapWheels(wheels);
            path = links > 0 ? Evenly(path, links) : path;
            List<Vector2> inner = Outline.Inset(path, thick);
            List<Vector2> outer = links > 0 ? Cleats(path, brush.Read(_spec.Cleat)) : path;
            float half = brush.Read(_spec.Width) * 0.5f;
            brush.Soup.Strip(Lift(outer, half), Lift(outer, -half), true, brush.Skin);
            brush.Soup.Strip(Lift(inner, -half), Lift(inner, half), true, brush.Skin);
            brush.Soup.Strip(Lift(outer, -half), Lift(inner, -half), true, brush.Skin);
            brush.Soup.Strip(Lift(inner, half), Lift(outer, half), true, brush.Skin);
            brush.Commit(ShapeBrush.Crisp);
        }

        private static List<Vector3> Lift(List<Vector2> ring, float side)
        {
            return ring.ConvertAll(point => new Vector3(point.X, side, point.Y));
        }

        private static List<Vector2> WrapWheels(List<float[]> wheels)
        {
            var points = new List<Vector2>();
            foreach (float[] wheel in wheels)
            {
                for (int index = 0; index < Around; index++)
                {
                    float angle = index * 2f * MathF.PI / Around;
                    var offset = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                    points.Add(new Vector2(wheel[0], wheel[1]) + (offset * wheel[2]));
                }
            }

            return Hull2.Wrap(points);
        }

        private static List<Vector2> Evenly(List<Vector2> path, int count)
        {
            float total = 0f;
            for (int index = 0; index < path.Count; index++)
            {
                total += Vector2.Distance(path[index], path[(index + 1) % path.Count]);
            }

            var even = new List<Vector2>(count);
            float walked = 0f;
            int corner = 0;
            for (int index = 0; index < count; index++)
            {
                float goal = total * index / count;
                float length = Vector2.Distance(path[corner], path[(corner + 1) % path.Count]);
                while (walked + length < goal)
                {
                    walked += length;
                    corner++;
                    length = Vector2.Distance(path[corner], path[(corner + 1) % path.Count]);
                }

                float share = (goal - walked) / MathF.Max(length, 1e-5f);
                even.Add(Vector2.Lerp(path[corner], path[(corner + 1) % path.Count], share));
            }

            return even;
        }

        private static List<Vector2> Cleats(List<Vector2> path, float height)
        {
            List<Vector2> raised = Outline.Inset(path, -height);
            for (int index = 0; index < raised.Count; index += 2)
            {
                raised[index] = path[index];
            }

            return raised;
        }
    }
}
