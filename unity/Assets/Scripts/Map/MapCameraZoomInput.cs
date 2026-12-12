using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MapCameraZoomInput
    {
        private const float MinSpread = 1f;
        private const float ScrollDeadZone = 0.01f;

        private float _lastSpread;

        public void Release()
        {
            _lastSpread = 0f;
        }

        public bool Pinch(Touch first, Touch second, MapCameraZoom zoom, out Vector2 midpoint)
        {
            midpoint = (first.position + second.position) * 0.5f;
            bool isLifting = IsEnding(first) || IsEnding(second);
            float spread = Vector2.Distance(first.position, second.position);
            if (!isLifting && _lastSpread > MinSpread && spread > MinSpread)
            {
                zoom.Pinch(spread / _lastSpread);
            }

            _lastSpread = isLifting ? 0f : spread;
            return !isLifting;
        }

        public void Scroll(float notches, MapCameraZoom zoom)
        {
            if (Mathf.Abs(notches) > ScrollDeadZone)
            {
                zoom.Scroll(notches);
            }
        }

        private static bool IsEnding(Touch touch)
        {
            return touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
        }
    }
}
