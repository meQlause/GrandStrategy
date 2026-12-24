using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisFightPart : CrisisPart
    {
        private const float Spacing = 0.95f;
        private const float RankGap = 1.15f;
        private const float TiltReach = 2.6f;
        private const float RoundTime = 0.16f;
        private const float VehicleHeads = 3.6f;
        private const float GunHeight = 0.5f;
        private const float RoundSize = 0.05f;

        private readonly string[] _vehicles = { "ifv", "recon_light", "apc_wheeled" };
        private float _rounds;
        private float _shells;

        public CrisisFightPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        private Vector2 Ahead => CityLine.Turn(Config.angle * Mathf.Deg2Rad);

        protected override void Step(CrisisLens lens)
        {
            float amount = Amount() * lens.People;
            if (amount <= 0f)
            {
                return;
            }

            int each = Tools.Budget.Take(Mathf.RoundToInt(amount) * 2) / 2;
            for (int index = 0; index < each; index++)
            {
                Post(index, each, true, lens);
                Post(index, each, false, lens);
            }

            Vehicles(true, lens);
            Vehicles(false, lens);
            Exchange(each, lens);
        }

        private Vector2 PlaceOf(int index, int count, bool isOwn)
        {
            int across = Mathf.Max(1, (count + 1) / 2);
            float left = (index % across - (across - 1) * 0.5f) * Spacing + (Noise(index, 53) - 0.5f) * 0.4f;
            float back = Config.inner + index / across * RankGap + Noise(index, 59) * 0.4f;
            return LineOf(left, isOwn ? -back : back);
        }

        private Vector2 LineOf(float left, float ahead)
        {
            float bend = Mathf.Sin(left * 0.35f + Scene.Seed) * 0.5f;
            float shift = -Scene.Tilt * TiltReach;
            return Scene.Spot + (CityLine.Side(Ahead) * left + Ahead * (ahead + bend + shift)) * Unit;
        }

        private void Post(int index, int count, bool isOwn, CrisisLens lens)
        {
            Vector2 spot = PlaceOf(index, count, isOwn);
            float duck = Mathf.Clamp01(Mathf.Sin(lens.Time * 0.8f + index * 1.7f + (isOwn ? 0f : 2f)) * 3f) * 0.2f;
            var pose = new CrisisPose
            {
                Spot = Tools.Places.Ground(spot, RankGap * 0.002f),
                Size = lens.Head * lens.People * (1f - duck),
                Yaw = CrisisPose.YawFacing(isOwn ? Ahead : -Ahead) + (Noise(index, 61) - 0.5f) * 30f,
                IsShaded = true,
            };
            Tools.Draw.Add(isOwn ? "soldier" : "rebel", pose);
        }

        private void Vehicles(bool isOwn, CrisisLens lens)
        {
            string country = isOwn || Scene.Case.OtherId.Length == 0 ? Scene.Case.CountryId : Scene.Case.OtherId;
            int count = isOwn ? 3 : 1;
            for (int index = 0; index < count; index++)
            {
                float left = (index - (count - 1) * 0.5f) * Config.radius * 0.62f;
                Vector2 spot = LineOf(left, (isOwn ? -1f : 1f) * (Config.inner + RankGap * 3.2f));
                float turn = Mathf.Sin(lens.Time * 0.3f + index) * 0.12f;
                Vector2 way = Ahead + CityLine.Side(Ahead) * turn;
                Tools.Units.Add(
                    _vehicles[index % _vehicles.Length],
                    country,
                    new UnitPose
                    {
                        Position = Tools.Places.Ground(spot),
                        Heading = isOwn ? way : -way,
                        Length = lens.Head * VehicleHeads * lens.People,
                    }
                );
            }
        }

        private void Exchange(int each, CrisisLens lens)
        {
            _rounds += lens.Delta * Config.rate * Scene.Power;
            for (; _rounds >= 1f && each > 0; _rounds -= 1f)
            {
                bool isOwn = Random.value < 0.5f;
                Vector2 from = PlaceOf(Random.Range(0, each), each, isOwn);
                Vector2 until = PlaceOf(Random.Range(0, each), each, !isOwn) + Random.insideUnitCircle * lens.Head;
                Fire(from, until, lens.Head);
            }

            _shells += lens.Delta * Config.speed * Scene.Power;
            if (_shells >= 1f)
            {
                _shells = 0f;
                float left = (Random.value - 0.5f) * Config.radius * 1.6f;
                float ahead = Random.Range(-1f, 1f) * Config.inner;
                Tools.Effects.Explosion(Tools.Places.Ground(LineOf(left, ahead)), lens.Head * Random.Range(1f, 1.8f));
            }
        }

        private void Fire(Vector2 from, Vector2 until, float head)
        {
            Vector2 way = (until - from).normalized;
            Vector3 muzzle = Tools.Places.Ground(from + way * (head * 0.5f), head * GunHeight);
            Vector3 end = Tools.Places.Ground(until, head * GunHeight);
            Tools.Effects.Tracer(muzzle, end, RoundTime, head * RoundSize);
            var flash = new Vector4(1f, 0.82f, 0.45f, 1.1f);
            Tools.Effects.Emit(FxKind.Flash, muzzle, flash, new Vector3(0.08f, head * 0.4f, head * 0.55f));
        }
    }
}
