using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class Sortie
    {
        private static readonly string[] Wings = { "fighter", "fighter", "strike", "strike", "bomber" };

        private readonly WarLine _path = new WarLine();
        private Vector2 _heading;
        private float _place;
        private float _roll;

        public bool IsAttack { get; private set; }
        public string Unit { get; private set; }
        public int Bombs { get; set; }
        public Vector2 Spot { get; private set; }
        public Vector2 Heading => _heading;
        public float Roll => _roll;
        public float Share => _place / _path.Length;
        public bool IsDone => _place >= _path.Length;
        public float Presence => Mathf.Clamp01(Mathf.Min(Share, 1f - Share) * 14f);

        public static Sortie Plan((Vector2 Base, Vector2 Target) trip, bool isAttack, float length)
        {
            Vector2 gap = trip.Target - trip.Base;
            Vector2 way = gap.sqrMagnitude > 0.0001f ? gap.normalized : Vector2.up;
            var side = new Vector2(-way.y, way.x) * (length * 4.5f * (Random.value < 0.5f ? 1f : -1f));
            Vector2 start = trip.Target - way * Mathf.Clamp(gap.magnitude, length * 8f, Mathf.Max(2.6f, length * 16f));
            var sortie = new Sortie { IsAttack = isAttack, Unit = Wings[Random.Range(0, Wings.Length)] };
            Vector2[] points =
            {
                start,
                trip.Target - way * (length * 5f),
                trip.Target,
                trip.Target + way * (length * 3.6f) + side * 0.35f,
                trip.Target + way * (length * 2.6f) + side * 1.35f,
                trip.Target - way * (length * 3f) + side * 1.5f,
                start + side,
            };
            sortie.Curve(points);
            sortie._heading = way;
            sortie.Spot = start;
            return sortie;
        }

        public void Step(float delta, float speed)
        {
            _place += delta * speed;
            float place = Mathf.Min(_place, _path.Length);
            Vector2 next = _path.Heading(place, 0.05f);
            float turn = Vector2.SignedAngle(_heading, next) / Mathf.Max(delta, 0.008f);
            _roll = Mathf.Lerp(_roll, Mathf.Clamp(-turn * 0.55f, -63f, 63f), WarView.Damp(6f, delta));
            _heading = next;
            Spot = _path.Point(place);
        }

        private void Curve(Vector2[] points)
        {
            const int Steps = 12;
            for (int index = 0; index < points.Length - 1; index++)
            {
                Vector2 before = points[Mathf.Max(0, index - 1)];
                Vector2 after = points[Mathf.Min(points.Length - 1, index + 2)];
                for (int step = 0; step < Steps; step++)
                {
                    float share = step / (float)Steps;
                    _path.Add(Blend((before, points[index], points[index + 1], after), share));
                }
            }

            _path.Add(points[points.Length - 1]);
            _path.Finish(2);
        }

        private static Vector2 Blend((Vector2 A, Vector2 B, Vector2 C, Vector2 D) knot, float share)
        {
            Vector2 linear = (knot.C - knot.A) * share;
            Vector2 square = (knot.A * 2f - knot.B * 5f + knot.C * 4f - knot.D) * (share * share);
            Vector2 cube = (knot.B * 3f - knot.A - knot.C * 3f + knot.D) * (share * share * share);
            return (knot.B * 2f + linear + square + cube) * 0.5f;
        }
    }
}
