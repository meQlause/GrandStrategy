using System.Linq;
using GS.Research;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechLinks
    {
        private const float Known = 1.8f;
        private const float Waiting = 1.2f;
        private const float Turn = 12f;

        private readonly RectTransform _canvas;
        private readonly TechLayout _layout;
        private readonly TechState _state;

        public TechLinks(RectTransform canvas, TechLayout layout, TechState state)
        {
            _canvas = canvas;
            _layout = layout;
            _state = state;
        }

        public void Add(TechNode node)
        {
            foreach (int need in node.Needs.SelectMany(group => group).Where(_layout.Has))
            {
                Join(need, node.Index);
            }
        }

        private void Join(int need, int next)
        {
            bool isKnown = _state.Knows(need);
            float width = isKnown ? Known : Waiting;
            Color tone = !isKnown ? UiPalette.Line : _state.Knows(next) ? UiPalette.Bronze : UiPalette.BronzeFill;
            Vector2 start = _layout.Corner(need) + new Vector2(TechLayout.NodeWidth, TechLayout.NodeHeight / 2f);
            Vector2 end = _layout.Corner(next) + new Vector2(0f, TechLayout.NodeHeight / 2f);
            float bend = end.x - Turn;
            Line(new Vector4(start.x, start.y, bend, start.y), width, tone);
            Line(new Vector4(bend, start.y, bend, end.y), width, tone);
            Line(new Vector4(bend, end.y, end.x, end.y), width, tone);
        }

        private void Line(Vector4 path, float width, Color tone)
        {
            float half = width / 2f;
            float left = Mathf.Min(path.x, path.z) - half;
            float right = Mathf.Max(path.x, path.z) + half;
            float top = Mathf.Min(path.y, path.w) - half;
            float bottom = Mathf.Max(path.y, path.w) + half;
            Image line = UiFactory.Panel(_canvas, "Link", tone).GetComponent<Image>();
            line.raycastTarget = false;
            UiPlace.Set(line.rectTransform, new Vector4(0f, 1f, 0f, 1f), new Vector4(left, -bottom, right, -top));
        }
    }
}
