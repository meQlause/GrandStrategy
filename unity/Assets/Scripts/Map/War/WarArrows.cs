using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarArrows
    {
        private const int Samples = 56;
        private const float ShadowLift = 0.012f;
        private const float BaseLift = 0.02f;

        private readonly WarMesh _shadows = new WarMesh("WarArrowShadows", "AtlasWarArrow");
        private readonly WarMesh _arrows = new WarMesh("WarArrows", "AtlasWarArrow");
        private readonly TerrainSurface _surface;

        public WarArrows(TerrainSurface surface)
        {
            _surface = surface;
        }

        public void Begin()
        {
            _shadows.Clear();
            _arrows.Clear();
        }

        public void Finish()
        {
            _shadows.Upload();
            _arrows.Upload();
        }

        public void Draw()
        {
            _shadows.Draw();
            _arrows.Draw();
        }

        public void Add(ArrowSpec spec, float point)
        {
            float length = spec.Until - spec.From;
            if (spec.Color.w < 0.01f || length <= spec.Width)
            {
                return;
            }

            float head = Mathf.Min(spec.Width * 1.9f, length * 0.5f);
            for (int index = 0; index < Samples; index++)
            {
                float share = index / (Samples - 1f);
                float place = spec.From + length * share;
                Vector2 spot = Middle(spec, place);
                Vector2 heading = spec.Path.Heading(place, spec.Width * 0.6f);
                var side = new Vector2(-heading.y, heading.x);
                float ground = spec.IsSea ? 0f : Mathf.Max(0f, _surface.HeightAt(spot.x, spot.y));
                float rise = spec.Lift * Mathf.Sin(Mathf.PI * Mathf.Min(1f, share * 1.02f)) * 0.9f;
                var size = new Vector4(length, spec.Width, head, point);
                Pair(_arrows, (spot, ground + BaseLift + rise, side * spec.Width), spec, (share, size, 0f));
                Vector2 cast = spot + new Vector2(-spec.Lift * 0.45f, -spec.Lift * 0.4f) * Mathf.Sin(Mathf.PI * share);
                Pair(_shadows, (cast, ground + ShadowLift, side * spec.Width), spec, (share, size, 1f));
                if (index > 0)
                {
                    _arrows.Quad(_arrows.Count - 4);
                    _shadows.Quad(_shadows.Count - 4);
                }
            }
        }

        private static Vector2 Middle(ArrowSpec spec, float place)
        {
            float span = spec.Width * 0.6f;
            Vector2 before = spec.Path.Point(Mathf.Max(0f, place - span));
            return (before + spec.Path.Point(Mathf.Min(spec.Path.Length, place + span))) * 0.5f;
        }

        private static void Pair(
            WarMesh mesh,
            (Vector2 Spot, float Height, Vector2 Side) place,
            ArrowSpec spec,
            (float Share, Vector4 Size, float IsShadow) form
        )
        {
            float mode =
                form.IsShadow > 0.5f ? 2f
                : spec.IsDashed ? 1f
                : 0f;
            for (int edge = -1; edge <= 1; edge += 2)
            {
                Vector2 spot = place.Spot + place.Side * edge;
                var shape = new Vector4(form.Share, edge, spec.Flow, mode);
                mesh.Add(new Vector3(spot.x, place.Height, spot.y), spec.Color, shape, form.Size);
            }
        }
    }
}
