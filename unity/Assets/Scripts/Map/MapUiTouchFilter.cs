using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GS.Unity.Map
{
    internal sealed class MapUiTouchFilter
    {
        private HashSet<int> _blocked = new HashSet<int>();
        private HashSet<int> _next = new HashSet<int>();

        public void Observe()
        {
            _next.Clear();
            for (int index = 0; index < Input.touchCount; index++)
            {
                Touch touch = Input.GetTouch(index);
                bool isStartOverUi = touch.phase == TouchPhase.Began && IsOverUi(touch.fingerId);
                if (isStartOverUi || _blocked.Contains(touch.fingerId))
                {
                    _next.Add(touch.fingerId);
                }
            }

            (_blocked, _next) = (_next, _blocked);
        }

        public bool IsBlocked(Touch touch)
        {
            return _blocked.Contains(touch.fingerId);
        }

        private static bool IsOverUi(int fingerId)
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId);
        }
    }
}
