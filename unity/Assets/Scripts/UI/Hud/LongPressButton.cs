using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GS.Unity.UI
{
    public sealed class LongPressButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private Action _onTap;
        private Action _onLongPress;
        private float _holdSeconds;
        private float _startedAt = -1f;

        public void Bind(Action onTap, Action onLongPress, float holdSeconds)
        {
            _onTap = onTap;
            _onLongPress = onLongPress;
            _holdSeconds = holdSeconds;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _startedAt = Time.unscaledTime;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_startedAt < 0f)
            {
                return;
            }

            if (eventData.dragging)
            {
                _startedAt = -1f;
                return;
            }

            bool isLong = Time.unscaledTime - _startedAt >= _holdSeconds;
            _startedAt = -1f;
            (isLong ? _onLongPress : _onTap)?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _startedAt = -1f;
        }

        private void Update()
        {
            if (_startedAt >= 0f && Time.unscaledTime - _startedAt >= _holdSeconds)
            {
                _startedAt = -1f;
                _onLongPress?.Invoke();
            }
        }
    }
}
