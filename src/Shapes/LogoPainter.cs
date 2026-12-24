using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GS.Shapes
{
    internal static class LogoPainter
    {
        private const int Finer = 4;
        private const float Margin = 0.02f;

        private static readonly Vector3 Lamp = Vector3.Normalize(new Vector3(-0.5f, 0.75f, 0.62f));
        private static readonly float[] SlotTones = { 1f, 0.42f, 0.6f, 1.12f, 0.3f, 0.8f, 1.9f, 1.3f };

        public static byte[] Paint(ShapeMesh mesh, LogoView view)
        {
            var canvas = new LogoCanvas(view.Size * Finer);
            List<LogoPoint> points = Project(mesh, view, canvas.Size);
            for (int index = 0; index < mesh.Triangles.Count; index += 3)
            {
                LogoPoint first = points[mesh.Triangles[index]];
                LogoPoint second = points[mesh.Triangles[index + 1]];
                canvas.Triangle(first, second, points[mesh.Triangles[index + 2]]);
            }

            return LogoInk.Resolve(canvas, Finer);
        }

        private static List<LogoPoint> Project(ShapeMesh mesh, LogoView view, int size)
        {
            Matrix4x4 turn =
                Matrix4x4.CreateScale(view.Squash, 1f, 1f)
                * Matrix4x4.CreateRotationZ(view.Yaw * MathF.PI / 180f)
                * Matrix4x4.CreateRotationX((view.Pitch - 90f) * MathF.PI / 180f);
            List<Vector3> places = mesh.Vertices.Select(item => Vector3.Transform(item.Position, turn)).ToList();
            Vector2 middle = Middle(places);
            float reach = places.Aggregate(1e-4f, (most, item) => MathF.Max(most, (FlatOf(item) - middle).Length()));
            float scale = size * (0.5f - Margin) / reach;
            var points = new List<LogoPoint>(places.Count);
            for (int index = 0; index < places.Count; index++)
            {
                Vector2 flat = ((FlatOf(places[index]) - middle) * scale) + new Vector2(size * 0.5f);
                points.Add(new LogoPoint(flat, places[index].Z * scale, ToneOf(mesh.Vertices[index], turn)));
            }

            return points;
        }

        private static Vector2 FlatOf(Vector3 place) => new Vector2(place.X, place.Y);

        private static Vector2 Middle(List<Vector3> places)
        {
            var low = new Vector2(float.MaxValue);
            var high = new Vector2(float.MinValue);
            foreach (Vector3 place in places)
            {
                low = Vector2.Min(low, FlatOf(place));
                high = Vector2.Max(high, FlatOf(place));
            }

            return (low + high) * 0.5f;
        }

        private static float ToneOf(ShapeVertex vertex, Matrix4x4 turn)
        {
            Vector3 normal = Vector3.TransformNormal(vertex.Normal, turn);
            float light = MathF.Max(Vector3.Dot(normal, Lamp), 0f);
            float shine = MathF.Pow(light, 14f) * 0.35f;
            float body = ((0.2f + (light * 0.8f)) * (0.35f + (0.65f * vertex.Shade))) + shine;
            float slot = SlotTones[Math.Clamp(vertex.Skin.Slot, 0, SlotTones.Length - 1)];
            float edge = 1f + (vertex.Skin.Edge * 0.35f);
            return vertex.Skin.Slot == ShapeSkin.Glow ? 1.25f : body * slot * edge;
        }
    }
}
