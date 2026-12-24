using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FrontRibbon
    {
        private const float Lift = 0.014f;
        private const int MaxSamples = 260;
        private const int MaxVertices = 40000;
        private const float ToothGap = 21f;

        private static readonly Vector4 Dark = new Vector4(0.07f, 0.055f, 0.04f, 0.85f);
        private static readonly Vector4 Light = new Vector4(1f, 0.93f, 0.74f, 1f);

        private readonly WarMesh _mesh = new WarMesh("WarRibbon", "AtlasWarRibbon");
        private readonly TerrainSurface _surface;
        private readonly List<Vector2> _spots = new List<Vector2>();
        private readonly List<Vector2> _normals = new List<Vector2>();

        public FrontRibbon(TerrainSurface surface)
        {
            _surface = surface;
        }

        public void Begin() => _mesh.Clear();

        public void Finish() => _mesh.Upload();

        public void Draw() => _mesh.Draw();

        public void Add(FrontScene scene, WarView view)
        {
            float alpha = scene.Fade * view.Ribbon;
            foreach (WarLine line in scene.Lines)
            {
                if (line.Length > view.UnitsPerPoint * 12f && alpha > 0.01f && _mesh.Count < MaxVertices)
                {
                    AddLine(scene, view, line, alpha);
                }
            }
        }

        private void AddLine(FrontScene scene, WarView view, WarLine line, float alpha)
        {
            float point = view.UnitsPerPoint;
            Sample(scene, line, Mathf.Clamp(Mathf.CeilToInt(line.Length / (point * 5f)), 2, MaxSamples));
            Band((-5.2f * point, 4.4f * point), Fade(Dark, alpha));
            if (view.Distance < view.Config.scale.teethUntil)
            {
                AddTeeth(scene, line, point, alpha);
            }

            Band((-4f * point, -0.6f * point), Fade(scene.PusherColor, alpha));
            Band((-0.6f * point, 0.8f * point), Fade(Light, alpha));
            Band((0.8f * point, 3.2f * point), Fade(scene.HolderColor, alpha));
        }

        private void Sample(FrontScene scene, WarLine line, int count)
        {
            _spots.Clear();
            _normals.Clear();
            for (int index = 0; index <= count; index++)
            {
                float place = line.Length * index / count;
                _spots.Add(line.Point(place));
                _normals.Add(scene.NormalAt(line, place));
            }
        }

        private void Band((float Low, float High) band, Vector4 color)
        {
            for (int index = 0; index < _spots.Count; index++)
            {
                int first = Put(_spots[index] + _normals[index] * band.Low, color);
                Put(_spots[index] + _normals[index] * band.High, color);
                if (index > 0 && Vector2.Dot(_normals[index], _normals[index - 1]) > 0f)
                {
                    _mesh.Quad(first - 2);
                }
            }
        }

        private void AddTeeth(FrontScene scene, WarLine line, float point, float alpha)
        {
            int count = Mathf.FloorToInt(line.Length / (ToothGap * point));
            for (int index = 0; index < count; index++)
            {
                float place = ToothGap * point * (index + 0.5f);
                Vector2 spot = line.Point(place);
                Vector2 normal = scene.NormalAt(line, place);
                Tooth(spot, normal * point, new Vector3(7.4f, 1.4f, 14.4f), Fade(Dark, alpha));
                Tooth(spot, normal * point, new Vector3(5f, 1.6f, 11.2f), Fade(scene.PusherColor, alpha));
            }
        }

        private void Tooth(Vector2 spot, Vector2 normal, Vector3 size, Vector4 color)
        {
            var side = new Vector2(normal.y, -normal.x);
            int first = Put(spot + normal * size.y - side * size.x, color);
            Put(spot + normal * size.y + side * size.x, color);
            Put(spot + normal * size.z, color);
            _mesh.Triangle(first, first + 1, first + 2);
        }

        private int Put(Vector2 spot, Vector4 color)
        {
            float height = Mathf.Max(TerrainSurface.WaterLevel, _surface.HeightAt(spot.x, spot.y));
            return _mesh.Add(new Vector3(spot.x, height + Lift, spot.y), color, Vector4.zero, Vector4.zero);
        }

        private static Vector4 Fade(Vector4 color, float alpha) =>
            new Vector4(color.x, color.y, color.z, color.w * alpha);
    }
}
