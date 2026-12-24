using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal static class VertexShade
    {
        private const int Rays = 18;
        private const int Steps = 5;
        private const float Strength = 1.35f;
        private const float Golden = 2.399963f;
        private const float Darkest = 0.18f;

        private static readonly Vector3[] Directions = BuildDirections();

        public static List<ShapeVertex> Apply(IReadOnlyList<ShapeVertex> vertices, IReadOnlyList<int> triangles)
        {
            var grid = new VoxelGrid(vertices, triangles);
            var shaded = new List<ShapeVertex>(vertices.Count);
            foreach (ShapeVertex vertex in vertices)
            {
                shaded.Add(vertex.WithShade(ShadeOf(vertex, grid)));
            }

            return shaded;
        }

        private static float ShadeOf(ShapeVertex vertex, VoxelGrid grid)
        {
            float blocked = 0f;
            float total = 0f;
            Vector3 start = vertex.Position + (vertex.Normal * grid.Cell * 1.4f);
            foreach (Vector3 direction in Directions)
            {
                float facing = Vector3.Dot(direction, vertex.Normal);
                if (facing <= 0.1f)
                {
                    continue;
                }

                total += facing;
                blocked += facing * Blocked(start, direction, grid);
            }

            return Math.Clamp(1f - (blocked / MathF.Max(total, 0.001f) * Strength), Darkest, 1f);
        }

        private static float Blocked(Vector3 start, Vector3 direction, VoxelGrid grid)
        {
            float reach = grid.Cell * 0.7f;
            for (int step = 0; step < Steps; step++)
            {
                if (grid.IsFull(start + (direction * reach)))
                {
                    return 1f - ((float)step / (Steps + 2));
                }

                reach += grid.Cell * (1f + (step * 0.6f));
            }

            return 0f;
        }

        private static Vector3[] BuildDirections()
        {
            var directions = new Vector3[Rays * 2];
            for (int index = 0; index < directions.Length; index++)
            {
                float height = 1f - (2f * (index + 0.5f) / directions.Length);
                float ring = MathF.Sqrt(1f - (height * height));
                float angle = index * Golden;
                directions[index] = new Vector3(MathF.Cos(angle) * ring, MathF.Sin(angle) * ring, height);
            }

            return directions;
        }
    }
}
