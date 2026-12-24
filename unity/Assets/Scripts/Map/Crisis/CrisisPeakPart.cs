using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisPeakPart : CrisisPart
    {
        private const int Sides = 72;
        private const int Rings = 18;
        private const float VentShare = 0.13f;
        private const float VentDip = 0.16f;
        private const float GullyShare = 0.2f;
        private const float GullyScale = 9f;
        private const float RimDrop = 0.012f;
        private const int Streams = 4;
        private const float StreamWidth = 0.0055f;
        private const float GlowMark = 5f / 255f;

        private static readonly Color Ash = new Color(0.44f, 0.385f, 0.33f, 0f);
        private static readonly Color Rock = new Color(0.24f, 0.2f, 0.18f, 0f);
        private static readonly Color Lava = new Color(1f, 0.36f, 0.07f, GlowMark);

        private readonly List<Vector3> _points = new List<Vector3>();
        private readonly List<Color> _colors = new List<Color>();
        private readonly List<int> _faces = new List<int>();
        private PropMesh _mesh;

        public CrisisPeakPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        public override void Reserve(CrisisLens lens, List<Vector3> pads) =>
            pads.Add(new Vector3(Scene.Spot.x, Scene.Spot.y, Config.radius));

        protected override void Step(CrisisLens lens)
        {
            float grown = Presence * lens.Landmarks;
            if (grown > 0f)
            {
                _mesh ??= Build();
                Tools.Draw.Add(_mesh, new CrisisPose { Spot = Tools.Places.Ground(Scene.Spot), Size = 1f });
            }
        }

        private PropMesh Build()
        {
            float floor = Tools.Places.Ground(Scene.Spot).y;
            for (int ring = 0; ring <= Rings; ring++)
            {
                for (int side = 0; side < Sides; side++)
                {
                    Corner(ring / (float)Rings, side, floor);
                }
            }

            for (int ring = 0; ring < Rings; ring++)
            {
                for (int side = 0; side < Sides; side++)
                {
                    int own = ring * Sides + side;
                    int next = ring * Sides + (side + 1) % Sides;
                    _faces.AddRange(new[] { own, own + Sides, next, next, own + Sides, next + Sides });
                }
            }

            var mesh = new Mesh { name = "Crisis_peak" };
            mesh.SetVertices(_points);
            mesh.SetColors(_colors);
            mesh.SetTriangles(_faces, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return new PropMesh(mesh, Matrix4x4.identity);
        }

        private void Corner(float share, int side, float floor)
        {
            Vector2 way = CityLine.Turn(-side * Mathf.PI * 2f / Sides);
            float gully = CityHash.Noise(way * GullyScale, Scene.Seed & 63);
            float gap = share;
            Vector2 local = way * (gap * Config.radius);
            float slope = Mathf.Clamp01((gap - VentShare) / (1f - VentShare));
            float rise = Mathf.Pow(1f - slope, 2.3f) * (1f - (gully - 0.5f) * GullyShare * slope * 5f);
            rise -= gap < VentShare ? (1f - gap / VentShare) * VentDip : 0f;
            float ground = Tools.Places.Ground(Scene.Spot + local).y - floor;
            _points.Add(new Vector3(local.x, ground + rise * Config.lift - (share >= 1f ? RimDrop : 0f), local.y));
            _colors.Add(Shade(gap, side / (float)Sides, gully));
        }

        private Color Shade(float gap, float turn, float gully)
        {
            if (gap < VentShare * 0.75f)
            {
                return Lava;
            }

            for (int stream = 0; stream < Streams; stream++)
            {
                float middle = (stream + PropHash.Unit(Scene.Seed, stream, 91) * 0.7f) / Streams;
                float bend = Mathf.Sin(gap * 7f + stream * 2f) * 0.012f;
                float off = Mathf.Abs(Mathf.DeltaAngle((turn + bend) * 360f, middle * 360f)) / 360f;
                float reach = 0.45f + PropHash.Unit(Scene.Seed, stream, 92) * 0.35f;
                if (gap < reach && off * gap < StreamWidth)
                {
                    return Lava;
                }
            }

            return Color.Lerp(Rock, Ash, Mathf.Clamp01(gap * 1.25f + (gully - 0.5f) * 0.5f));
        }
    }
}
