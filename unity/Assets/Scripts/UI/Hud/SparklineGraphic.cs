using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class SparklineGraphic : MaskableGraphic
    {
        private const float Margin = 3f;

        private float[] _values = new float[0];
        private float _thickness = 2.5f;

        public void SetValues(double[] values, float thickness, Color tone)
        {
            _values = new float[values.Length];
            for (int index = 0; index < values.Length; index++)
            {
                _values[index] = (float)values[index];
            }

            _thickness = thickness;
            color = tone;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            if (_values.Length < 2)
            {
                return;
            }

            Rect rect = GetPixelAdjustedRect();
            float low = _values[0];
            float high = _values[0];
            foreach (float value in _values)
            {
                low = Mathf.Min(low, value);
                high = Mathf.Max(high, value);
            }

            float span = Mathf.Max(high - low, 1e-9f);
            bool isFlat = high - low < 1e-9f;
            Vector2 previous = Point(rect, 0, low, span, isFlat);
            for (int index = 1; index < _values.Length; index++)
            {
                Vector2 next = Point(rect, index, low, span, isFlat);
                AddSegment(helper, previous, next);
                previous = next;
            }
        }

        private Vector2 Point(Rect rect, int index, float low, float span, bool isFlat)
        {
            float x = rect.xMin + (rect.width * index / (_values.Length - 1));
            float fraction = isFlat ? 0.5f : (_values[index] - low) / span;
            return new Vector2(x, rect.yMin + Margin + (fraction * (rect.height - (2f * Margin))));
        }

        private void AddSegment(VertexHelper helper, Vector2 from, Vector2 to)
        {
            Vector2 direction = (to - from).normalized;
            Vector2 offset = new Vector2(-direction.y, direction.x) * (_thickness * 0.5f);
            int start = helper.currentVertCount;
            helper.AddVert(from - offset, color, Vector4.zero);
            helper.AddVert(from + offset, color, Vector4.zero);
            helper.AddVert(to + offset, color, Vector4.zero);
            helper.AddVert(to - offset, color, Vector4.zero);
            helper.AddTriangle(start, start + 1, start + 2);
            helper.AddTriangle(start, start + 2, start + 3);
        }
    }
}
