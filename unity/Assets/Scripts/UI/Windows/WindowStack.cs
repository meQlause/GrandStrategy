using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GS.Unity.UI
{
    internal sealed class WindowStack : MonoBehaviour
    {
        private readonly List<UiWindow> _open = new List<UiWindow>();
        private readonly List<RaycastResult> _hits = new List<RaycastResult>();

        public Transform Dock { get; set; }
        public Func<bool> IsHeld { get; set; }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Raise();
            }

            Collect();
            if (_open.Count == 0)
            {
                return;
            }

            if (Dock != null && Dock.GetSiblingIndex() < _open[_open.Count - 1].transform.GetSiblingIndex())
            {
                Dock.SetAsLastSibling();
            }

            for (int index = 0; index < _open.Count; index++)
            {
                _open[index].Dim(UiMetrics.IsWide && index < _open.Count - 1);
            }

            if (Input.GetKeyDown(KeyCode.Escape) && !IsHeld())
            {
                _open[_open.Count - 1].Close?.Invoke();
            }
        }

        private void Raise()
        {
            if (EventSystem.current == null)
            {
                return;
            }

            var pointer = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
            _hits.Clear();
            EventSystem.current.RaycastAll(pointer, _hits);
            UiWindow window = _hits.Count > 0 ? _hits[0].gameObject.GetComponentInParent<UiWindow>() : null;
            if (window != null)
            {
                window.transform.SetAsLastSibling();
            }
        }

        private void Collect()
        {
            _open.Clear();
            foreach (Transform child in transform)
            {
                if (child.gameObject.activeSelf && child.TryGetComponent(out UiWindow window))
                {
                    _open.Add(window);
                }
            }
        }
    }
}
