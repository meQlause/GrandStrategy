using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisFightPart : CrisisPart
    {
        private const float FrontFill = 0.9f;
        private const float RearFill = 0.25f;
        private const float StreetLift = 0.0026f;
        private const float VehicleReach = 0.62f;
        private const float TiltReach = 2.6f;
        private const float RoundTime = 0.16f;
        private const float VehicleHeads = 1.7f;
        private const float GunHeight = 0.5f;
        private const float RoundSize = 0.05f;

        private readonly string[] _vehicles = { "ifv", "recon_light", "apc_wheeled" };
        private readonly List<Vector2> _own = new List<Vector2>();
        private readonly List<Vector2> _foe = new List<Vector2>();
        private float _rounds;
        private float _shells;

        public CrisisFightPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        private Vector2 Way => CityLine.Turn(Config.angle * Mathf.Deg2Rad);

        protected override void Step(CrisisLens lens)
        {
            float amount = Amount() * lens.People;
            if (amount <= 0f)
            {
                return;
            }

            _own.Clear();
            _foe.Clear();
            int most = Tools.Budget.Take(Mathf.RoundToInt(amount) * 2);
            List<Vector2> stands = Scene.Town.Stands;
            for (int index = 0; index < stands.Count && _own.Count + _foe.Count < most; index++)
            {
                Post(index, stands[index], lens);
            }

            Vehicles(true, lens);
            Vehicles(false, lens);
            Exchange(lens);
        }

        private float Ahead(Vector2 spot)
        {
            Vector2 local = (spot - Scene.Spot) / Unit;
            float left = Vector2.Dot(local, CityLine.Side(Way));
            return Vector2.Dot(local, Way) + Mathf.Sin(left * 0.35f + Scene.Seed) * 0.5f + Scene.Tilt * TiltReach;
        }

        private void Post(int index, Vector2 spot, CrisisLens lens)
        {
            float ahead = Ahead(spot);
            float depth = Mathf.Abs(ahead) - Config.inner;
            float held = Mathf.Clamp01(depth * 2f) * Mathf.Clamp01((Config.radius - depth) * 2f);
            if (held <= 0f || Noise(index, 53) > Mathf.Lerp(FrontFill, RearFill, depth / Config.radius))
            {
                return;
            }

            bool isOwn = ahead < 0f;
            float duck = Mathf.Clamp01(Mathf.Sin(lens.Time * 0.8f + index * 1.7f + (isOwn ? 0f : 2f)) * 3f) * 0.2f;
            var pose = new CrisisPose
            {
                Spot = Tools.Places.Ground(spot, StreetLift),
                Size = lens.Head * lens.People * (1f - duck) * held * Config.size,
                Yaw = CrisisPose.YawFacing(isOwn ? Way : -Way) + (Noise(index, 61) - 0.5f) * 40f,
                IsShaded = true,
            };
            Tools.Draw.Add(isOwn ? "soldier" : "rebel", pose);
            (isOwn ? _own : _foe).Add(spot);
        }

        private void Vehicles(bool isOwn, CrisisLens lens)
        {
            string country = isOwn || Scene.Case.OtherId.Length == 0 ? Scene.Case.CountryId : Scene.Case.OtherId;
            int left = isOwn ? 3 : 1;
            foreach (TownPost post in Scene.Town.Ring(Config.radius * VehicleReach * Unit))
            {
                float ahead = Ahead(post.Spot);
                if (left == 0 || ahead < 0f != isOwn || Mathf.Abs(ahead) < Config.inner)
                {
                    continue;
                }

                left--;
                var pose = new UnitPose
                {
                    Position = Tools.Places.Ground(post.Spot, StreetLift),
                    Heading = -post.Heading,
                    Length = lens.Head * VehicleHeads * lens.People,
                };
                Tools.Units.Add(_vehicles[left % _vehicles.Length], country, pose);
            }
        }

        private void Exchange(CrisisLens lens)
        {
            _rounds += lens.Delta * Config.rate * Scene.Power;
            for (; _rounds >= 1f && _own.Count > 0 && _foe.Count > 0; _rounds -= 1f)
            {
                bool isOwn = Random.value < 0.5f;
                List<Vector2> shooters = isOwn ? _own : _foe;
                List<Vector2> targets = isOwn ? _foe : _own;
                Vector2 until = targets[Random.Range(0, targets.Count)] + Random.insideUnitCircle * lens.Head;
                Fire(shooters[Random.Range(0, shooters.Count)], until, lens.Head);
            }

            _shells += lens.Delta * Config.speed * Scene.Power;
            if (_shells >= 1f)
            {
                _shells = 0f;
                float left = (Random.value - 0.5f) * Config.radius * 1.6f;
                float ahead = Random.Range(-1f, 1f) * Config.inner - Scene.Tilt * TiltReach;
                Vector2 spot = Scene.Spot + (CityLine.Side(Way) * left + Way * ahead) * Unit;
                Tools.Effects.Explosion(Tools.Places.Ground(spot), lens.Head * Random.Range(1f, 1.8f));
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
