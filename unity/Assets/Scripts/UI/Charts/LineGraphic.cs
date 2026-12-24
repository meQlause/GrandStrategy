using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class LineGraphic : MaskableGraphic
    {
        private const float AreaAlpha = 0.22f;
        private const int DotSides = 12;

        private readonly List<(Vector2[] Path, Color Tone)> _lines = new List<(Vector2[], Color)>();
        private bool _isFilled;
        private float _width = 3f;
        private bool _isInverted;

        public bool IsStacked { get; set; }

        public void Show(IReadOnlyList<ChartSeries> series, ChartScale scale, bool isInverted)
        {
            _lines.Clear();
            _isInverted = isInverted;
            _isFilled = series.Count == 1;
            _width = UiMetrics.Units(2.2f);
            for (int index = 0; index < series.Count; index++)
            {
                _lines.Add((Path(series[index], scale), ChartColors.Pick(index)));
            }

            raycastTarget = false;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            Rect rect = GetPixelAdjustedRect();
            if (IsStacked)
            {
                Bands(helper, rect);
                return;
            }

            foreach ((Vector2[] path, Color tone) in _lines)
            {
                for (int index = 1; index < path.Length; index++)
                {
                    Vector2 from = PointAt(rect, path[index - 1]);
                    Vector2 next = PointAt(rect, path[index]);
                    Fill(helper, (from, next), rect.yMin, tone);
                    Stroke(helper, from, next, tone);
                }

                if (path.Length > 0)
                {
                    Dot(helper, PointAt(rect, path[path.Length - 1]), tone);
                }
            }
        }

        private void Bands(VertexHelper helper, Rect rect)
        {
            for (int line = 0; line < _lines.Count; line++)
            {
                (Vector2[] path, Color tone) = _lines[line];
                for (int index = 1; index < path.Length; index++)
                {
                    Vector2 from = PointAt(rect, path[index - 1]);
                    Vector2 next = PointAt(rect, path[index]);
                    var floor = new Vector2(from.x, Floor(rect, line, index - 1));
                    var end = new Vector2(next.x, Floor(rect, line, index));
                    Quad(helper, new[] { floor, from, next, end }, new[] { tone, tone, tone, tone });
                }
            }
        }

        private float Floor(Rect rect, int line, int index) =>
            line == 0 || index >= _lines[line - 1].Path.Length
                ? rect.yMin
                : PointAt(rect, _lines[line - 1].Path[index]).y;

        private static Vector2 PointAt(Rect rect, Vector2 unit) =>
            new Vector2(rect.xMin + unit.x * rect.width, rect.yMin + unit.y * rect.height);

        private static void Quad(VertexHelper helper, Vector2[] corners, Color[] tones)
        {
            int start = helper.currentVertCount;
            for (int index = 0; index < corners.Length; index++)
            {
                helper.AddVert(corners[index], tones[index], Vector4.zero);
            }

            helper.AddTriangle(start, start + 1, start + 2);
            helper.AddTriangle(start, start + 2, start + 3);
        }

        private Vector2[] Path(ChartSeries series, ChartScale scale)
        {
            var path = new Vector2[series.Points.Count];
            for (int index = 0; index < path.Length; index++)
            {
                float height = scale.Height(series.Points[index].Value);
                path[index] = new Vector2(scale.Across(series.Points[index].Time), _isInverted ? 1f - height : height);
            }

            return path;
        }

        private void Fill(VertexHelper helper, (Vector2 From, Vector2 To) edge, float floor, Color tone)
        {
            if (!_isFilled)
            {
                return;
            }

            var top = new Color(tone.r, tone.g, tone.b, AreaAlpha);
            var bottom = new Color(tone.r, tone.g, tone.b, 0f);
            var corners = new[] { new Vector2(edge.From.x, floor), edge.From, edge.To, new Vector2(edge.To.x, floor) };
            Quad(helper, corners, new[] { bottom, top, top, bottom });
        }

        private void Stroke(VertexHelper helper, Vector2 from, Vector2 end, Color tone)
        {
            Vector2 along = (end - from).normalized;
            Vector2 side = new Vector2(-along.y, along.x) * (_width * 0.5f);
            var corners = new[] { from - side, from + side, end + side, end - side };
            Quad(helper, corners, new[] { tone, tone, tone, tone });
        }

        private void Dot(VertexHelper helper, Vector2 centre, Color tone)
        {
            int start = helper.currentVertCount;
            helper.AddVert(centre, tone, Vector4.zero);
            for (int index = 0; index <= DotSides; index++)
            {
                float angle = index * Mathf.PI * 2f / DotSides;
                var offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (_width * 1.4f);
                helper.AddVert(centre + offset, tone, Vector4.zero);
            }

            for (int index = 1; index <= DotSides; index++)
            {
                helper.AddTriangle(start, start + index, start + index + 1);
            }
        }
    }
}
