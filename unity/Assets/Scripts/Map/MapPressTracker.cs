using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MapPressTracker
    {
        private const float DragThreshold = 14f;
        private const float LongPressTime = 0.45f;

        private bool _isDragged;
        private bool _isLongFired;
        private float _pressStart;
        private Vector2 _pressPos;
        private Vector2 _lastPos;

        public bool IsPressing { get; private set; }
        public bool IsDragging => _isDragged;
        public bool IsTap => !_isDragged && !_isLongFired;

        public void Begin(Vector2 pos, float time)
        {
            IsPressing = true;
            _isDragged = false;
            _isLongFired = false;
            _pressStart = time;
            _pressPos = pos;
            _lastPos = pos;
        }

        public void BeginDrag(Vector2 pos, float time)
        {
            Begin(pos, time);
            _isDragged = true;
        }

        public void Stop()
        {
            IsPressing = false;
        }

        public Vector2 Move(Vector2 pos)
        {
            _isDragged |= Vector2.Distance(pos, _pressPos) > DragThreshold;
            Vector2 delta = _isDragged ? pos - _lastPos : Vector2.zero;
            _lastPos = pos;
            return delta;
        }

        public bool TakeLongPress(float time)
        {
            bool isDue = !_isDragged && !_isLongFired && time - _pressStart >= LongPressTime;
            _isLongFired |= isDue;
            return isDue;
        }
    }
}
