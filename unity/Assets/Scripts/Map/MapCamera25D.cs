using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GS.Unity.Map
{
    public sealed class MapCamera25D : MonoBehaviour
    {
        private const float DragThreshold = 14f;
        private const float LongPressTime = 0.45f;

        private WorldMap25D _map;
        private Camera _cam;
        private Vector3 _target = Vector3.zero;
        private float _zoom = 0.75f;
        private MapCameraConfig _limits = new MapCameraConfig();
        private bool _pressing;
        private bool _dragged;
        private bool _longFired;
        private float _pressStart;
        private Vector2 _pressPos;
        private Vector2 _lastPos;
        private float _lastPinchDist;

        public float Zoom => _zoom;
        public Vector3 Target => _target;
        public Camera View => _cam;

        public event Action<WorldCountryEntry> CountryTapped;
        public event Action<WorldCountryEntry> CountryLongPressed;

        public void Initialize(WorldMap25D map, Camera cam)
        {
            _map = map;
            _cam = cam;
            ApplyCameraTransform();
        }

        public void Configure(MapCameraConfig limits)
        {
            _limits = limits;
        }

        public void FocusOn(float uvX, float uvY, float targetZoom = 0.25f)
        {
            if (_map == null)
            {
                return;
            }

            _target = _map.UvToWorld(uvX, uvY);
            _zoom = Mathf.Clamp01(targetZoom);
            ClampTarget();
            ApplyCameraTransform();
        }

        private void Update()
        {
            if (_cam == null || _map == null)
            {
                return;
            }

            if (Input.touchCount == 2)
            {
                HandlePinch();
            }
            else if (Input.touchCount == 1)
            {
                HandleTouch(Input.GetTouch(0));
            }
            else
            {
                HandleMouseFallback();
            }

            ApplyCameraTransform();
        }

        private void HandlePinch()
        {
            _pressing = false;
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);
            float dist = Vector2.Distance(t0.position, t1.position);
            if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
            {
                _lastPinchDist = dist;
                return;
            }

            float delta = (dist - _lastPinchDist) * 0.0018f;
            _zoom = Mathf.Clamp01(_zoom - delta);
            _lastPinchDist = dist;
        }

        private void HandleTouch(Touch touch)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            {
                _pressing = false;
                return;
            }

            if (touch.phase == TouchPhase.Began)
            {
                BeginPress(touch.position);
            }
            else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                ContinuePress(touch.position);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                EndPress(touch.position);
            }
        }

        private void HandleMouseFallback()
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f && !IsPointerOverUi())
            {
                _zoom = Mathf.Clamp01(_zoom - scroll * 0.08f);
            }

            if (Input.GetMouseButtonDown(0) && !IsPointerOverUi())
            {
                BeginPress(Input.mousePosition);
            }
            else if (Input.GetMouseButton(0) && _pressing)
            {
                ContinuePress(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0) && _pressing)
            {
                EndPress(Input.mousePosition);
            }
        }

        private static bool IsPointerOverUi() =>
            EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        private void BeginPress(Vector2 pos)
        {
            _pressing = true;
            _dragged = false;
            _longFired = false;
            _pressStart = Time.unscaledTime;
            _pressPos = pos;
            _lastPos = pos;
        }

        private void ContinuePress(Vector2 pos)
        {
            if (Vector2.Distance(pos, _pressPos) > DragThreshold)
            {
                _dragged = true;
            }

            if (_dragged)
            {
                Vector2 delta = pos - _lastPos;
                float speed = Mathf.Lerp(_limits.panNear, _limits.panFar, _zoom);
                _target.x -= delta.x * speed;
                _target.z -= delta.y * speed;
                ClampTarget();
            }
            else if (!_longFired && Time.unscaledTime - _pressStart >= LongPressTime)
            {
                _longFired = true;
                if (_map.PickCountry(_cam.ScreenPointToRay(pos), out WorldCountryEntry entry))
                {
                    CountryLongPressed?.Invoke(entry);
                }
            }

            _lastPos = pos;
        }

        private void EndPress(Vector2 pos)
        {
            if (!_dragged && !_longFired && _map.PickCountry(_cam.ScreenPointToRay(pos), out WorldCountryEntry entry))
            {
                CountryTapped?.Invoke(entry);
            }

            _pressing = false;
        }

        private void ClampTarget() => _target = MapCameraPose.Clamp(_target);

        private void ApplyCameraTransform() => MapCameraPose.Apply(_cam.transform, _target, _limits, _zoom);
    }
}
