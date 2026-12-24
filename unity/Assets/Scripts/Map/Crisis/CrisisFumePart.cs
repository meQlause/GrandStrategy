using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisFumePart : CrisisPart
    {
        private const float WideLimit = 0.42f;
        private const float WindShare = 0.35f;

        private static readonly Vector3 Wind = new Vector3(0.8f, 0f, 0.35f);
        private static readonly Vector4 White = new Vector4(1f, 1f, 1f, 1f);
        private static readonly Vector4 Soot = new Vector4(0.2f, 0.19f, 0.18f, 0.55f);
        private static readonly Vector4 Grey = new Vector4(0.62f, 0.62f, 0.6f, 0.42f);
        private static readonly Vector4 Tear = new Vector4(0.93f, 0.94f, 0.9f, 0.5f);
        private static readonly Vector4 Dust = new Vector4(0.72f, 0.6f, 0.42f, 0.42f);
        private static readonly Vector4 Spark = new Vector4(1f, 0.6f, 0.2f, 1.2f);

        private float _due;

        public CrisisFumePart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        protected override void Step(CrisisLens lens)
        {
            float amount = Amount();
            int count = Mathf.CeilToInt(amount);
            if (count == 0 || lens.Landmarks <= 0f)
            {
                return;
            }

            float size = Mathf.Min(Config.points * lens.UnitsPerPoint, WideLimit) * Mathf.Lerp(0.6f, 1f, Scene.Power);
            _due += lens.Delta * Config.rate * count * lens.Landmarks;
            for (; _due >= 1f; _due -= 1f)
            {
                int index = Random.Range(0, count);
                Vector2 spot = Middle + CrisisLayouts.Slot(Config, index, count, Scene.Seed) * SpanOf();
                if (Tools.Places.IsLand(spot))
                {
                    Puff(Tools.Places.Ground(spot, Config.lift * Unit), size);
                }
            }
        }

        private float SpanOf() => Config.layout == "scatter" && Config.radius <= 1f ? Scene.Reach : Unit;

        private void Puff(Vector3 spot, float size)
        {
            Vector2 side = Random.insideUnitCircle * (size * 0.35f);
            Vector3 place = spot + new Vector3(side.x, size * 0.2f, side.y);
            Vector3 drift = Vector3.up * (size * Random.Range(0.8f, 1.25f)) + Wind * (size * WindShare);
            switch (Config.tone)
            {
                case "fire":
                    Flame(place, size);
                    Smoke(place + Vector3.up * (size * 0.5f), drift, size, Soot);
                    break;
                case "dust":
                    Smoke(place, drift * 0.5f, size, Dust);
                    break;
                case "tear":
                    Smoke(place, drift * 0.4f, size, Tear);
                    break;
                case "grey":
                    Smoke(place, drift, size, Grey);
                    break;
                default:
                    Smoke(place, drift, size, Soot);
                    break;
            }
        }

        private void Flame(Vector3 place, float size)
        {
            Vector3 rise = Vector3.up * (size * 0.9f);
            var form = (White, new Vector3(Random.Range(0.5f, 0.85f), size * 0.55f, size * 0.28f));
            Tools.Effects.Drift(FxKind.Fire, place, rise, form);
            Tools.Effects.Drift(FxKind.Fire, place + rise * 0.15f, rise * 0.8f, form);
            if (Random.value < 0.35f)
            {
                Vector3 way = rise * 2f + Random.insideUnitSphere * size;
                Tools.Effects.Drift(FxKind.Streak, place, way, (Spark, new Vector3(0.7f, size * 0.03f, size * 0.01f)));
            }
        }

        private void Smoke(Vector3 place, Vector3 drift, float size, Vector4 color)
        {
            var form = (color, new Vector3(Random.Range(2.6f, 4.2f), size * 0.4f, size * Random.Range(1.2f, 1.8f)));
            Tools.Effects.Drift(FxKind.Smoke, place, drift, form);
        }
    }
}
