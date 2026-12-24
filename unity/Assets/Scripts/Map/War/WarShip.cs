using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarShip
    {
        private const float Bob = 0.002f;

        private static readonly Vector4 Wake = new Vector4(0.95f, 1f, 1f, 0.5f);

        private readonly string _unit;
        private readonly float _size;
        private Vector2 _spot;
        private Vector2 _heading;
        private float _speed;
        private float _presence;
        private float _gun;

        public WarShip(string unit, float size)
        {
            _unit = unit;
            _size = size;
            _gun = Random.value * 4f;
        }

        public Vector2 Spot => _spot;
        public Vector2 Heading => _heading;

        public void Sail(Vector2 goal, Vector2 facing, WarView view)
        {
            Vector2 gap = goal - _spot;
            float distance = gap.magnitude;
            if (_presence <= 0f || distance > view.Unit * 16f)
            {
                _spot = goal;
                _heading = facing;
                _presence = 0.01f;
                return;
            }

            float length = view.Unit;
            _speed = Mathf.Clamp(distance * 0.8f, 0f, length * 1.9f);
            _spot += distance > 0f ? gap / distance * Mathf.Min(distance, _speed * view.Delta) : Vector2.zero;
            bool isCruising = _speed > length * 0.22f;
            _heading = ArmyActor.Turn(_heading, isCruising ? gap : facing, WarView.Damp(1.1f, view.Delta));
            _presence = Mathf.Min(1f, _presence + view.Delta);
        }

        public void Show((WarTools Tools, SeaSpots Sea) kit, string country, float scale, WarView view)
        {
            float length = view.Unit * _size * scale;
            if (!kit.Sea.IsOpen(_spot, 0f))
            {
                return;
            }

            var pose = new UnitPose
            {
                Position = new Vector3(_spot.x, 0.004f + Mathf.Sin(view.Time * 1.3f + _spot.x * 9f) * Bob, _spot.y),
                Heading = _heading,
                Length = length * _presence * view.Models,
                Roll = Mathf.Sin(view.Time * 1.1f + _spot.y * 7f) * 1.5f,
                IsFree = true,
            };
            kit.Tools.Units.Add(_unit, country, pose);
            if (Random.value < view.Traffic * (5f + _speed / view.Unit * 16f))
            {
                Churn(kit.Tools.Effects, pose, length);
            }
        }

        public bool IsLoaded(float delta, float seconds)
        {
            _gun -= delta;
            if (_gun > 0f)
            {
                return false;
            }

            _gun = seconds * Random.Range(0.6f, 1.6f);
            return true;
        }

        private static void Churn(FxRecipes effects, UnitPose pose, float length)
        {
            var ahead = new Vector3(pose.Heading.x, 0f, pose.Heading.y);
            var side = new Vector3(ahead.z, 0f, -ahead.x);
            for (int edge = -1; edge <= 1; edge += 2)
            {
                Vector3 spot = pose.Position - ahead * (length * 0.3f) + side * (length * 0.07f * edge);
                spot.y = 0.006f;
                var form = (Wake, new Vector3(2.6f, length * 0.05f, length * 0.2f));
                effects.Drift(FxKind.Foam, spot, side * (edge * length * 0.05f), form);
            }
        }
    }
}
