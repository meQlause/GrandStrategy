using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MapCameraZoom
    {
        private MapCameraConfig _limits = new MapCameraConfig();
        private float _goalLog;
        private float _nowLog;
        private float _ceiling = 1f;

        public MapCameraZoom(float initial)
        {
            Snap(initial);
        }

        public float Value => ToZoom(_nowLog);
        public float Ceiling => _ceiling;
        public bool IsSettled => Mathf.Abs(_goalLog - _nowLog) < _limits.settleEpsilon;

        public void Configure(MapCameraConfig limits)
        {
            float keep = Value;
            _limits = limits;
            Snap(keep);
        }

        public void Refit(Camera view)
        {
            _ceiling = MapCameraPose.MaxZoom(_limits, view);
            Snap(Mathf.Min(Value, _ceiling));
        }

        public void Pinch(float ratio)
        {
            Move(-Mathf.Log(ratio) * _limits.pinchGain);
        }

        public void Scroll(float notches)
        {
            Move(-notches * _limits.scrollStep);
        }

        public void Snap(float zoom)
        {
            _goalLog = Mathf.Clamp(Mathf.Log(MapCameraPose.Distance(_limits, zoom)), LowLog(), HighLog());
            _nowLog = _goalLog;
        }

        public void Step(float seconds)
        {
            _nowLog = Mathf.Lerp(_nowLog, _goalLog, 1f - Mathf.Exp(-_limits.zoomRate * seconds));
        }

        private void Move(float deltaLog)
        {
            _goalLog = Mathf.Clamp(_goalLog + deltaLog, LowLog(), HighLog());
        }

        private float LowLog()
        {
            return Mathf.Log(Mathf.Max(_limits.minDistance, _limits.nearLimit));
        }

        private float HighLog()
        {
            float fit = MapCameraPose.Distance(_limits, _ceiling);
            return Mathf.Max(LowLog(), Mathf.Log(Mathf.Min(fit, _limits.farLimit)));
        }

        private float ToZoom(float logDistance)
        {
            float span = Mathf.Max(_limits.maxDistance - _limits.minDistance, 0.0001f);
            return Mathf.Clamp01((Mathf.Exp(logDistance) - _limits.minDistance) / span);
        }
    }
}
