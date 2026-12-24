using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LineFx
    {
        private const float CityReach = 0.45f;

        private static readonly Vector4 Smoke = new Vector4(0.33f, 0.31f, 0.295f, 0.36f);
        private static readonly Vector4 CitySmoke = new Vector4(0.27f, 0.255f, 0.245f, 0.45f);
        private static readonly Vector4 Flash = new Vector4(1f, 0.8f, 0.45f, 1f);
        private static readonly Vector4 Ping = new Vector4(1f, 0.42f, 0.2f, 0.9f);

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private float _blast;
        private float _smoke;
        private float _ping;

        public LineFx(FrontScene scene, WarTools tools)
        {
            _scene = scene;
            _tools = tools;
        }

        public void Signal(WarView view)
        {
            _ping -= view.Delta;
            if (_ping <= 0f && _scene.HasCenter && !_scene.Track.IsOver && view.Distance > view.Config.scale.pingFrom)
            {
                _ping = view.IsMoving ? 1.1f : 2.2f;
                float size = view.UnitsPerPoint * 17f;
                Vector3 spot = _scene.Ground(_scene.Center, 0.1f);
                _tools.Effects.Emit(FxKind.Ring, spot, Ping, new Vector3(1.2f, size * 0.25f, size));
            }
        }

        public void Step(WarView view)
        {
            if (_scene.Track.IsOver || _scene.Lines.Count == 0)
            {
                return;
            }

            float point = view.UnitsPerPoint;
            _blast -= view.Delta * _scene.Heat * (1.4f + _scene.Lines.Count * 0.3f);
            if (_blast < 0f)
            {
                _blast = 0.16f;
                Blast(Mathf.Clamp(22f * point, 0.03f, 0.2f), view.Unit);
            }

            _smoke -= view.Delta * (0.4f + _scene.Heat);
            if (_smoke < 0f)
            {
                _smoke = 0.11f;
                Smolder(Mathf.Clamp(26f * point, 0.05f, 0.26f), view.Unit);
            }

            BurnCities(view);
        }

        private void Blast(float scale, float length)
        {
            _scene.PickSpot(Random.value, out Vector2 spot, out Vector2 normal);
            spot += normal * (Random.Range(-0.42f, 0.58f) * length * 1.7f);
            if (!_scene.IsLand(spot))
            {
                return;
            }

            float size = scale * Random.Range(0.6f, 1.3f);
            if (Random.value < 0.42f)
            {
                _tools.Effects.Explosion(_scene.Ground(spot, 0f), size);
                _tools.Sounds.Play("blast");
                return;
            }

            Vector3 flash = _scene.Ground(spot, size * 0.3f);
            _tools.Effects.Emit(FxKind.Flash, flash, Flash, new Vector3(0.12f, size * 1.2f, size * 1.5f));
        }

        private void Smolder(float size, float length)
        {
            _scene.PickSpot((Random.Range(0, 9) + 0.5f) / 9f, out Vector2 spot, out Vector2 normal);
            if (_scene.IsLand(spot))
            {
                Vector3 place = _scene.Ground(spot + normal * (length * 0.5f), size * 0.3f);
                var form = (Smoke, new Vector3(3.4f, size * 0.35f, size * 1.6f));
                _tools.Effects.Drift(FxKind.Smoke, place, new Vector3(size * 0.22f, size * 0.55f, 0f), form);
            }
        }

        private void BurnCities(WarView view)
        {
            float size = Mathf.Clamp(24f * view.UnitsPerPoint, 0.05f, 0.2f);
            foreach ((Vector2 spot, int _) in _tools.Cities.CitiesOf(_scene.Track.Holder.CountryId))
            {
                bool isNear = (spot - _scene.Center).sqrMagnitude < view.Distance * view.Distance;
                if (!isNear || Random.value > view.Delta * 5f || !IsUnderFire(spot))
                {
                    continue;
                }

                Vector2 place = spot + Random.insideUnitCircle * (view.Unit * 0.7f);
                FxKind kind = Random.value < 0.3f ? FxKind.Fire : FxKind.Smoke;
                var form = (CitySmoke, new Vector3(2.8f, size * 0.35f, size * 1.5f));
                var rise = new Vector3(size * 0.25f, size * 0.7f, 0f);
                _tools.Effects.Drift(kind, _scene.Ground(place, size * 0.4f), rise, form);
            }
        }

        private bool IsUnderFire(Vector2 spot)
        {
            foreach (WarLine line in _scene.Lines)
            {
                for (int index = 0; index < line.Count; index += 3)
                {
                    if ((line.Point(index) - spot).sqrMagnitude < CityReach * CityReach)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
