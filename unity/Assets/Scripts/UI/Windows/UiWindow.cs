using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class UiWindow : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        private const float HeadHeight = 46f;
        private const float Kept = 90f;
        private const float Shade = 0.14f;

        private Image _shade;
        private bool _isGripped;

        public Action Close { get; set; }

        public bool IsDragged { get; private set; }

        public static UiWindow Attach(RectTransform root, Action close)
        {
            UiWindow window = root.gameObject.AddComponent<UiWindow>();
            window.Close = close;
            return window;
        }

        public void Dim(bool isDimmed)
        {
            if (_shade == null)
            {
                RectTransform cover = UiFactory.Panel(transform, "Shade", new Color(0f, 0f, 0f, Shade));
                UiFactory.Stretch(cover);
                _shade = cover.GetComponent<Image>();
                _shade.raycastTarget = false;
            }

            _shade.enabled = isDimmed;
            _shade.transform.SetAsLastSibling();
        }

        public void OnBeginDrag(PointerEventData data)
        {
            var rect = (RectTransform)transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, data.pressPosition, null, out Vector2 local);
            float height = HeadHeight * UiMetrics.Scale;
            _isGripped = UiMetrics.IsWide && local.y >= rect.rect.yMax - height;
        }

        public void OnDrag(PointerEventData data)
        {
            if (!_isGripped)
            {
                return;
            }

            IsDragged = true;
            var rect = (RectTransform)transform;
            float scale = rect.lossyScale.x;
            Vector3 position = rect.position + (Vector3)data.delta;
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            float width = corners[2].x - corners[0].x;
            float height = corners[2].y - corners[0].y;
            var low = new Vector2(corners[0].x, corners[0].y) + data.delta;
            float kept = Kept * UiMetrics.Scale * scale;
            float grip = HeadHeight * UiMetrics.Scale * scale;
            position.x += Mathf.Clamp(low.x, kept - width, Screen.width - kept) - low.x;
            position.y += Mathf.Clamp(low.y, grip - height, Screen.height - height) - low.y;
            rect.position = position;
        }
    }
}
