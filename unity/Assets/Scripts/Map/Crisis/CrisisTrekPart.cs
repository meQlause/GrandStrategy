using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisTrekPart : CrisisPart
    {
        private const int GroupSize = 7;
        private const float GroupGap = 8f;
        private const float StepRate = 2.6f;
        private const float EndShare = 0.05f;
        private const float SeaReach = 4f;

        private readonly WarLine _line = new WarLine();
        private float _time;
        private bool _isSea;
        private bool _isSought;

        public CrisisTrekPart(CrisisPartConfig config, CrisisScene scene, CrisisTools tools)
            : base(config, scene, tools) { }

        protected override void Step(CrisisLens lens)
        {
            Seek();
            _time = lens.Time;
            float amount = Amount();
            if (_line.Length <= 0f || lens.People <= 0f || amount <= 0f)
            {
                return;
            }

            int groups = Mathf.Clamp(Mathf.CeilToInt(_line.Length / (GroupGap * Unit)), 1, Mathf.CeilToInt(amount));
            for (int index = 0; index < groups; index++)
            {
                float travelled = index * _line.Length / groups + lens.Time * Config.speed * Unit;
                Band(index, Mathf.Repeat(travelled, _line.Length), lens);
            }
        }

        private void Seek()
        {
            if (_isSought)
            {
                return;
            }

            _isSought = true;
            Vector2 toward = Tools.Places.Home(Scene.Case.OtherId);
            bool isByLand =
                Tools.Places.TryGate(Scene.Country, Scene.Spot, toward, out Vector2 gate)
                && Tools.Routes.Find((Scene.Spot, gate), IsHome, false, _line);
            if (!isByLand && Tools.Places.Sea(Scene.Spot, SeaReach, out Vector2 shore))
            {
                Vector2 beyond = shore + (toward - shore).normalized * SeaReach;
                _isSea = Tools.Routes.Find((shore, beyond), cell => true, true, _line);
            }
        }

        private bool IsHome(int cell) => Tools.Places.CountryAt(cell) == Scene.Country;

        private void Band(int index, float along, CrisisLens lens)
        {
            Vector2 middle = _line.Point(along);
            Vector3 ground = Tools.Places.Ground(middle);
            float ends = Mathf.Clamp01(Mathf.Min(along, _line.Length - along) / (_line.Length * EndShare));
            if (ends <= 0f || !Tools.Draw.IsSeen(ground))
            {
                return;
            }

            Vector2 heading = _line.Heading(along, Unit * 2f);
            float size = lens.Head * lens.People * ends;
            if (_isSea || index % 2 == 0)
            {
                var cart = new CrisisPose { Spot = ground, Size = size * (_isSea ? 3f : 1.7f), IsShaded = !_isSea };
                cart.Yaw = CrisisPose.YawAlong(heading) + Mathf.Sin(lens.Time + index) * (_isSea ? 5f : 0f);
                Tools.Draw.Add(_isSea ? "boat" : "cart", cart);
            }

            int count = _isSea ? 0 : Tools.Budget.Take(GroupSize);
            for (int own = 0; own < count; own++)
            {
                Walker(index * GroupSize + own, own, (middle, heading), size);
            }
        }

        private void Walker(int index, int own, (Vector2 Spot, Vector2 Heading) band, float size)
        {
            float back = (own / 2 + Noise(index, 73) * 0.8f) * 0.8f + 1.2f;
            float side = (own % 2 - 0.5f) * 0.9f + (Noise(index, 79) - 0.5f) * 0.5f;
            Vector2 spot = band.Spot + (CityLine.Side(band.Heading) * side - band.Heading * back) * size;
            float hop = Mathf.Abs(Mathf.Sin(_time * StepRate * Mathf.PI + index)) * 0.07f * size;
            var pose = new CrisisPose
            {
                Spot = Tools.Places.Ground(spot, hop),
                Hop = hop,
                Size = size,
                Yaw = CrisisPose.YawFacing(band.Heading) + (Noise(index, 83) - 0.5f) * 24f,
                IsShaded = true,
            };
            Tools.Draw.Add(Model(index), pose);
        }
    }
}
