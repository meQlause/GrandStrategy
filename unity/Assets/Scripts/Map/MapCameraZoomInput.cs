using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MapCameraZoomInput
    {
        private const float MinSpread = 1f;
        private const float ScrollDeadZone = 0.01f;

        private float _lastSpread;

        public void Pinch(Touch first, Touch second, MapCameraZoom zoom)
        {
            float spread = Vector2.Distance(first.position, second.position);
            bool isStart = first.phase == TouchPhase.Began || second.phase == TouchPhase.Began;
            if (!isStart && _lastSpread > MinSpread && spread > MinSpread)
            {
                zoom.Pinch(spread / _lastSpread);
            }

            _lastSpread = spread;
        }

        public void Scroll(float notches, MapCameraZoom zoom)
        {
            if (Mathf.Abs(notches) > ScrollDeadZone)
            {
                zoom.Scroll(notches);
            }
        }
    }
}
