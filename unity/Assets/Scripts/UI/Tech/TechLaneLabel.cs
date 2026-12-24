using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class TechLaneLabel : MonoBehaviour
    {
        private RectTransform _canvas;
        private RectTransform _self;
        private float _home;

        public void Follow(RectTransform canvas)
        {
            _canvas = canvas;
            _self = (RectTransform)transform;
            _home = _self.anchoredPosition.x;
        }

        private void LateUpdate()
        {
            Vector2 place = _self.anchoredPosition;
            place.x = _home - Mathf.Min(0f, _canvas.anchoredPosition.x);
            _self.anchoredPosition = place;
        }
    }
}
