using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisFleetPart : CrisisPart
    {
        private const float SeaReach = 3.2f;
        private const float ShipHeads = 9f;
        private const float WakeRate = 5f;
        private const float DeepGap = 0.35f;
        private const int DeepSteps = 12;
        private const float ArcReach = 3.4f;
        private const float ArcBack = 1.7f;
        private const float ArcStep = 0.62f;
        private const float SweepShare = 0.4f;

        private static readonly Vector4 Wake = new Vector4(0.92f, 0.97f, 1f, 0.5f);

        private Vector2 _sea;
        private Vector2 _outward;
        private float _length;
        private bool _hasSea;
        private bool _isSought;

        public CrisisFleetPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        protected override void Step(CrisisLens lens)
        {
            Seek();
            float amount = Amount() * lens.Landmarks;
            if (!_hasSea || amount <= 0f)
            {
                return;
            }

            _outward = (_sea - Scene.Home).normalized;
            _length = Mathf.Max(lens.Head * ShipHeads, Config.points * lens.UnitsPerPoint);
            int count = Mathf.RoundToInt(amount);
            for (int index = 0; index < count; index++)
            {
                Patrol(index, count, lens);
            }

            for (int index = 0; index <= Config.least; index++)
            {
                Wait(index, lens.Time);
            }
        }

        private void Wait(int index, float time)
        {
            Vector2 local = CityLine.Side(_outward) * (index - Config.least * 0.5f) - _outward * 0.55f;
            Vector2 spot = _sea + local * _length;
            if (Tools.Places.IsLand(spot))
            {
                return;
            }

            float bob = Mathf.Sin(time * 0.6f + index * 2f) * 4f;
            var pose = new CrisisPose
            {
                Spot = Tools.Places.Ground(spot),
                Size = _length * 0.72f,
                Roll = bob * 0.4f,
                Yaw = CrisisPose.YawAlong(_outward) + bob + Noise(index, 71) * 30f,
            };
            Tools.Draw.Add("cargo", pose);
        }

        private void Seek()
        {
            if (_isSought)
            {
                return;
            }

            _isSought = true;
            _hasSea = Tools.Places.Sea(Scene.Home, SeaReach, out _sea);
            Vector2 outward = (_sea - Scene.Home).normalized;
            for (int step = 0; step < DeepSteps && Tools.Places.CoastGap(_sea) > -DeepGap; step++)
            {
                _sea += outward * (DeepGap / DeepSteps * 2f);
            }
        }

        private void Patrol(int index, int count, CrisisLens lens)
        {
            Vector2 side = CityLine.Side(_outward);
            float cycle = lens.Time * 0.035f + index * 0.37f;
            float sweep = Mathf.SmoothStep(-0.5f, 0.5f, Mathf.PingPong(cycle, 1f)) * SweepShare;
            float turn = (index - (count - 1) * 0.5f + sweep) * ArcStep;
            Vector2 spoke = _outward * Mathf.Cos(turn) + side * Mathf.Sin(turn);
            Vector2 along = CityLine.Side(spoke);
            Vector2 heading = Mathf.Repeat(cycle, 2f) < 1f ? along : -along;
            float reach = ArcReach + (Noise(index, 73) - 0.5f) * 0.5f;
            Vector2 spot = _sea + (spoke * reach - _outward * ArcBack) * _length;
            if (Tools.Places.IsLand(spot))
            {
                return;
            }

            var pose = new UnitPose
            {
                Position = Tools.Places.Ground(spot),
                Heading = heading,
                Length = _length,
                IsFree = true,
            };
            Tools.Units.Add(index % 2 == 0 ? "frigate" : "corvette_patrol", Scene.Case.OtherId, pose);
            if (Random.value < lens.Delta * WakeRate)
            {
                Vector3 stern = Tools.Places.Ground(spot - heading * (_length * 0.45f), 0.002f);
                Tools.Effects.Emit(FxKind.Foam, stern, Wake, new Vector3(2.4f, _length * 0.05f, _length * 0.2f));
            }
        }
    }
}
