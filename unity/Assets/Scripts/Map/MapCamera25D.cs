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
        private readonly MapCameraZoom _zoomState = new MapCameraZoom(0.75f);
        private float _fitAspect = -1f;
        private MapCameraConfig _limits = new MapCameraConfig();
        private bool _pressing;
        private bool _dragged;
        private bool _longFired;
        private float _pressStart;
        private Vector2 _pressPos;
        private Vector2 _lastPos;
        private readonly MapCameraZoomInput _zoomInput = new MapCameraZoomInput();

        public float Zoom => _zoomState.Value;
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
            _zoomState.Configure(limits);
            _fitAspect = -1f;
        }

        public void FocusOn(float uvX, float uvY, float targetZoom = 0.25f)
        {
            if (_map == null)
            {
                return;
            }

            _target = _map.UvToWorld(uvX, uvY);
            RefitZoom();
            _zoomState.Snap(targetZoom);
            ClampTarget();
            ApplyCameraTransform();
        }

        private void Update()
        {
            if (_cam == null || _map == null)
            {
                return;
            }

            RefitZoom();
            if (Input.touchCount == 2)
            {
                _pressing = false;
                _zoomInput.Pinch(Input.GetTouch(0), Input.GetTouch(1), _zoomState);
            }
            else if (Input.touchCount == 1)
            {
                HandleTouch(Input.GetTouch(0));
            }
            else
            {
                HandleMouseFallback();
            }

            _zoomState.Step(Time.unscaledDeltaTime);
            ClampTarget();
            ApplyCameraTransform();
        }

        private void RefitZoom()
        {
            if (!Mathf.Approximately(_fitAspect, _cam.aspect))
            {
                _fitAspect = _cam.aspect;
                _zoomState.Refit(_cam);
            }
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
            if (!IsPointerOverUi())
            {
                _zoomInput.Scroll(Input.mouseScrollDelta.y, _zoomState);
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
                float speed = Mathf.Lerp(_limits.panNear, _limits.panFar, _zoomState.Value);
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

        private void ClampTarget()
        {
            Rect footprint = MapCameraPose.Footprint(_limits, _zoomState.Value, _cam);
            _target = MapCameraPose.Clamp(_target, footprint, _limits.edgeMargin);
        }

        private void ApplyCameraTransform() => MapCameraPose.Apply(_cam.transform, _target, _limits, _zoomState.Value);
    }
}
