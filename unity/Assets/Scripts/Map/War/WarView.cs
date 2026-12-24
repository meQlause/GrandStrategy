using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarView
    {
        private const float DotsPerPoint = 160f;

        private readonly float _tangent;
        private readonly float _points;

        public WarView(WarStageConfig config, Camera camera)
        {
            Config = config;
            Camera = camera;
            _tangent = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            WarScaleConfig scale = config.scale;
            float height = Screen.dpi > 0f ? Screen.height * DotsPerPoint / Screen.dpi : scale.pointsDefault;
            _points = Mathf.Clamp(height, scale.pointsMin, scale.pointsMax);
        }

        public WarStageConfig Config { get; }
        public Camera Camera { get; }
        public Vector2 Target { get; private set; }
        public float Distance { get; private set; }
        public float UnitsPerPoint { get; private set; }
        public float Unit { get; private set; }
        public float Models { get; private set; }
        public float Arrows { get; private set; }
        public float Ribbon { get; private set; }
        public float Delta { get; private set; }
        public float Traffic { get; private set; }
        public float Time { get; private set; }
        public bool IsMoving { get; private set; }
        public bool IsShort { get; private set; }

        public void Update(Vector3 target, float delta, bool isPlain)
        {
            WarScaleConfig scale = Config.scale;
            Target = new Vector2(target.x, target.z);
            Distance = Vector3.Distance(Camera.transform.position, target);
            UnitsPerPoint = 2f * Distance * _tangent / _points;
            float far = Mathf.Clamp01((Distance - 2f) / 4f);
            float points = Mathf.Lerp(scale.unitPointsNear, scale.unitPointsFar, far);
            Unit = Mathf.Clamp(points * UnitsPerPoint, scale.unitMin, scale.unitMax);
            Models = isPlain ? 0f : 1f - Smooth(scale.modelsFadeFrom, scale.modelsFadeTo, Distance);
            Arrows = isPlain ? 1f : Smooth(scale.arrowsFadeFrom, scale.arrowsFadeTo, Distance);
            Ribbon = 1f;
            Delta = delta;
            Traffic = delta * Models * Models;
            Time += delta;
        }

        public void Follow(WarReplay replay)
        {
            IsMoving = replay.IsMoving;
            IsShort = replay.IsShort;
        }

        public static float Smooth(float from, float until, float value)
        {
            float share = Mathf.Clamp01((value - from) / (until - from));
            return share * share * (3f - 2f * share);
        }

        public static float Damp(float rate, float delta) => 1f - Mathf.Exp(-rate * delta);
    }
}
