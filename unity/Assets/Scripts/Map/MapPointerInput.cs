using UnityEngine;
using UnityEngine.EventSystems;

namespace GS.Unity.Map
{
    internal sealed class MapPointerInput
    {
        private readonly MapPressTracker _press = new MapPressTracker();
        private readonly MapUiTouchFilter _uiTouches = new MapUiTouchFilter();

        public void Observe()
        {
            _uiTouches.Observe();
        }

        public bool IsBlocked(Touch touch)
        {
            return _uiTouches.IsBlocked(touch);
        }

        public void Cancel()
        {
            _press.Stop();
        }

        public float ScrollNotches()
        {
            return Input.touchCount == 0 && !IsOverUi() ? Input.mouseScrollDelta.y : 0f;
        }

        public PointerStep Poll(float time)
        {
            if (Input.touchCount == 1)
            {
                return PollTouch(Input.GetTouch(0), time);
            }

            return Input.touchCount == 0 ? PollMouse(time) : Idle();
        }

        private PointerStep PollTouch(Touch touch, float time)
        {
            bool isActive = touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary;
            if (_uiTouches.IsBlocked(touch))
            {
                return Idle();
            }

            if (touch.phase == TouchPhase.Began)
            {
                return Begin(touch.position, time);
            }

            if (isActive)
            {
                return _press.IsPressing ? Continue(touch.position, time) : Rebase(touch.position, time);
            }

            return touch.phase == TouchPhase.Ended ? End(touch.position) : Idle();
        }

        private PointerStep PollMouse(float time)
        {
            Vector2 position = Input.mousePosition;
            if (Input.GetMouseButtonDown(0) && !IsOverUi())
            {
                return Begin(position, time);
            }

            if (Input.GetMouseButton(0) && _press.IsPressing)
            {
                return Continue(position, time);
            }

            return Input.GetMouseButtonUp(0) ? End(position) : Idle();
        }

        private PointerStep Begin(Vector2 position, float time)
        {
            _press.Begin(position, time);
            return new PointerStep(PointerKind.Began, position, Vector2.zero);
        }

        private PointerStep Rebase(Vector2 position, float time)
        {
            _press.BeginDrag(position, time);
            return new PointerStep(PointerKind.Began, position, Vector2.zero);
        }

        private PointerStep Continue(Vector2 position, float time)
        {
            Vector2 delta = _press.Move(position);
            if (_press.IsDragging)
            {
                return new PointerStep(PointerKind.Dragged, position, delta);
            }

            bool isLong = _press.TakeLongPress(time);
            return new PointerStep(isLong ? PointerKind.LongPressed : PointerKind.None, position, Vector2.zero);
        }

        private PointerStep End(Vector2 position)
        {
            bool isTap = _press.IsPressing && _press.IsTap;
            _press.Stop();
            return new PointerStep(isTap ? PointerKind.Tapped : PointerKind.None, position, Vector2.zero);
        }

        private PointerStep Idle()
        {
            _press.Stop();
            return new PointerStep(PointerKind.None, Vector2.zero, Vector2.zero);
        }

        private static bool IsOverUi()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
