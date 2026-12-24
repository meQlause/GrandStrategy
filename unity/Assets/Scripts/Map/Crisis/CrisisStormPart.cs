using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisStormPart : CrisisPart
    {
        private const float CloudLife = 5.5f;
        private const float RainLife = 0.34f;
        private const float RainRate = 70f;
        private const float WideLimit = 0.85f;
        private const float BoltOdds = 0.3f;

        private static readonly Vector4 Cloud = new Vector4(0.27f, 0.31f, 0.37f, 0.62f);
        private static readonly Vector4 Rain = new Vector4(0.75f, 0.86f, 1f, 0.32f);
        private static readonly Vector4 Bolt = new Vector4(0.8f, 0.88f, 1f, 0.9f);
        private static readonly Vector3 Slant = new Vector3(0.28f, -1f, 0.1f);

        private float _clouds;
        private float _drops;

        public CrisisStormPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        protected override void Step(CrisisLens lens)
        {
            float power = Presence * Scene.Power * lens.Landmarks;
            if (power <= 0f)
            {
                return;
            }

            float size = Mathf.Min(Config.points * lens.UnitsPerPoint, WideLimit);
            Vector2 middle = Middle + new Vector2(Mathf.Sin(lens.Time * 0.13f), Mathf.Cos(lens.Time * 0.09f)) * size;
            _clouds += lens.Delta * Config.rate * power;
            for (; _clouds >= 1f; _clouds -= 1f)
            {
                Swirl(middle, size);
            }

            _drops += lens.Delta * RainRate * power * lens.People;
            for (; _drops >= 1f; _drops -= 1f)
            {
                Pour(middle, size);
            }

            if (Random.value < lens.Delta * BoltOdds * power)
            {
                Vector3 spot = Over(middle, Random.insideUnitCircle * size, size * 0.8f);
                Tools.Effects.Emit(FxKind.Flash, spot, Bolt, new Vector3(0.16f, size * 1.6f, size * 2.2f));
            }
        }

        private void Swirl(Vector2 middle, float size)
        {
            float share = Mathf.Sqrt(Random.Range(0.06f, 1f));
            Vector2 way = CityLine.Turn(Random.value * Mathf.PI * 2f);
            Vector2 along = CityLine.Side(way) * (size * 0.34f * (1.3f - share)) - way * (size * 0.05f);
            float puff = size * Mathf.Lerp(0.35f, 0.62f, share);
            var form = (Cloud, new Vector3(CloudLife, puff * 0.7f, puff));
            Vector3 spot = Over(middle, way * (share * size * 1.5f), size * 0.8f);
            Tools.Effects.Drift(FxKind.Smoke, spot, new Vector3(along.x, 0f, along.y), form);
        }

        private void Pour(Vector2 middle, float size)
        {
            Vector3 spot = Over(middle, Random.insideUnitCircle * (size * 1.5f), size * 0.7f);
            var form = (Rain, new Vector3(RainLife, size * 0.006f, size * 0.004f));
            Tools.Effects.Drift(FxKind.Streak, spot, Slant * (size * 0.7f / RainLife), form);
        }

        private Vector3 Over(Vector2 middle, Vector2 local, float height) =>
            Tools.Places.Ground(middle + local, height);
    }
}
