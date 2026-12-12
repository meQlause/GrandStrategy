using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MapPinchAnchor
    {
        private Vector2 _screen;
        private Vector3 _grab;

        public bool IsHeld { get; private set; }

        public void Hold(Camera view, Vector2 screen)
        {
            if (!IsHeld)
            {
                _grab = Ground(view, screen);
                IsHeld = true;
            }

            _screen = screen;
        }

        public Vector3 Shift(Camera view)
        {
            return _grab - Ground(view, _screen);
        }

        public void Regrab(Camera view)
        {
            _grab = Ground(view, _screen);
        }

        public void Release()
        {
            IsHeld = false;
        }

        private static Vector3 Ground(Camera view, Vector2 screen)
        {
            Ray ray = view.ScreenPointToRay(screen);
            float reach = ray.direction.y < -0.0001f ? -ray.origin.y / ray.direction.y : 0f;
            return ray.origin + ray.direction * reach;
        }
    }
}
