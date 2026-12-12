using System;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class MapCamera25D : MonoBehaviour
    {
        private WorldMap25D _map;
        private Camera _cam;
        private Vector3 _target = Vector3.zero;
        private readonly MapCameraZoom _zoomState = new MapCameraZoom(0.75f);
        private float _fitAspect = -1f;
        private MapCameraConfig _limits = new MapCameraConfig();
        private readonly MapPointerInput _pointer = new MapPointerInput();
        private readonly MapPinchAnchor _anchor = new MapPinchAnchor();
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
            _pointer.Observe();
            ReadInput();
            _zoomState.Step(Time.unscaledDeltaTime);
            ApplyCameraTransform();
            if (_anchor.IsHeld)
            {
                _target += _anchor.Shift(_cam);
            }

            SoftClampTarget();
            ApplyCameraTransform();
            SettleAnchor();
        }

        private void ReadInput()
        {
            if (Input.touchCount == 2)
            {
                HandlePinch(Input.GetTouch(0), Input.GetTouch(1));
                return;
            }

            _zoomInput.Release();
            Apply(_pointer.Poll(Time.unscaledTime));
            float notches = _pointer.ScrollNotches();
            if (Mathf.Abs(notches) > 0f)
            {
                _zoomInput.Scroll(notches, _zoomState);
                _anchor.Hold(_cam, Input.mousePosition);
            }
        }

        private void HandlePinch(Touch first, Touch second)
        {
            _pointer.Cancel();
            if (_pointer.IsBlocked(first) || _pointer.IsBlocked(second))
            {
                _zoomInput.Release();
            }
            else if (_zoomInput.Pinch(first, second, _zoomState, out Vector2 midpoint))
            {
                _anchor.Hold(_cam, midpoint);
            }
        }

        private void Apply(PointerStep step)
        {
            if (step.Kind == PointerKind.Began)
            {
                _anchor.Release();
            }
            else if (step.Kind == PointerKind.Dragged)
            {
                float speed = Mathf.Lerp(_limits.panNear, _limits.panFar, _zoomState.Value);
                _target.x -= step.Delta.x * speed;
                _target.z -= step.Delta.y * speed;
                ClampTarget();
            }
            else if (step.Kind != PointerKind.None)
            {
                Pick(step);
            }
        }

        private void Pick(PointerStep step)
        {
            if (_map.PickCountry(_cam.ScreenPointToRay(step.Position), out WorldCountryEntry entry))
            {
                (step.Kind == PointerKind.Tapped ? CountryTapped : CountryLongPressed)?.Invoke(entry);
            }
        }

        private void SettleAnchor()
        {
            if (!_anchor.IsHeld)
            {
                return;
            }

            if (Input.touchCount != 2 && _zoomState.IsSettled)
            {
                _anchor.Release();
            }
            else
            {
                _anchor.Regrab(_cam);
            }
        }

        private void RefitZoom()
        {
            if (!Mathf.Approximately(_fitAspect, _cam.aspect))
            {
                _fitAspect = _cam.aspect;
                _zoomState.Refit(_cam);
            }
        }

        private void SoftClampTarget()
        {
            Rect footprint = MapCameraPose.Footprint(_limits, _zoomState.Value, _cam);
            Vector3 goal = MapCameraPose.Clamp(_target, footprint, _limits.edgeMargin);
            _target = Vector3.Lerp(_target, goal, 1f - Mathf.Exp(-_limits.clampRate * Time.unscaledDeltaTime));
        }

        private void ClampTarget()
        {
            Rect footprint = MapCameraPose.Footprint(_limits, _zoomState.Value, _cam);
            _target = MapCameraPose.Clamp(_target, footprint, _limits.edgeMargin);
        }

        private void ApplyCameraTransform() => MapCameraPose.Apply(_cam.transform, _target, _limits, _zoomState.Value);
    }
}
