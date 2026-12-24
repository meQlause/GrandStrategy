using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarLine
    {
        private readonly List<Vector2> _points = new List<Vector2>();
        private readonly List<float> _reach = new List<float>();

        public int Count => _points.Count;
        public float Length { get; private set; }
        public Vector2 Last => _points[_points.Count - 1];

        public Vector2 Point(int index) => _points[index];

        public void Clear()
        {
            _points.Clear();
            _reach.Clear();
            Length = 0f;
        }

        public void Add(Vector2 point) => _points.Add(point);

        public void Reverse() => _points.Reverse();

        public void Finish(int smoothing)
        {
            for (int pass = 0; pass < smoothing; pass++)
            {
                Vector2 before = _points.Count > 0 ? _points[0] : Vector2.zero;
                for (int index = 1; index < _points.Count - 1; index++)
                {
                    Vector2 own = _points[index];
                    _points[index] = (before + own * 2f + _points[index + 1]) * 0.25f;
                    before = own;
                }
            }

            _reach.Clear();
            Length = 0f;
            for (int index = 0; index < _points.Count; index++)
            {
                Length += index > 0 ? Vector2.Distance(_points[index - 1], _points[index]) : 0f;
                _reach.Add(Length);
            }
        }

        public Vector2 Point(float distance)
        {
            int next = Find(distance);
            float span = Mathf.Max(_reach[next] - _reach[next - 1], 0.000001f);
            float mix = Mathf.Clamp01((distance - _reach[next - 1]) / span);
            return Vector2.LerpUnclamped(_points[next - 1], _points[next], mix);
        }

        public Vector2 Heading(float distance, float span)
        {
            Vector2 gap = Point(Mathf.Min(Length, distance + span)) - Point(Mathf.Max(0f, distance - span));
            return gap.sqrMagnitude > 0f ? gap.normalized : Vector2.right;
        }

        private int Find(float distance)
        {
            int low = 1;
            int high = _points.Count - 1;
            while (low < high)
            {
                int middle = (low + high) / 2;
                if (_reach[middle] < distance)
                {
                    low = middle + 1;
                }
                else
                {
                    high = middle;
                }
            }

            return low;
        }
    }
}
