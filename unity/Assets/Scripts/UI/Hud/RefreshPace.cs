using System;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class RefreshPace
    {
        private readonly float _seconds;
        private readonly Action _refresh;
        private float _nextAt;
        private bool _isDue;

        public RefreshPace(float seconds, Action refresh)
        {
            _seconds = seconds;
            _refresh = refresh;
        }

        private static bool IsTouched => Input.GetMouseButton(0) || Input.GetMouseButtonUp(0);

        public void Ask() => _isDue = true;

        public void Hurry()
        {
            _isDue = true;
            _nextAt = 0f;
        }

        public void Tick()
        {
            if (!_isDue || Time.unscaledTime < _nextAt || IsTouched)
            {
                return;
            }

            _isDue = false;
            _nextAt = Time.unscaledTime + _seconds;
            _refresh();
        }
    }
}
