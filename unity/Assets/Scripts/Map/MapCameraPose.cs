using UnityEngine;

namespace GS.Unity.Map
{
    internal static class MapCameraPose
    {
        public static float Distance(MapCameraConfig limits, float zoom)
        {
            return Mathf.Lerp(limits.minDistance, limits.maxDistance, zoom);
        }

        public static float Pitch(MapCameraConfig limits, float zoom)
        {
            return Mathf.Lerp(limits.pitchNear, limits.pitchFar, zoom) * Mathf.Deg2Rad;
        }

        public static Rect Footprint(MapCameraConfig limits, float zoom, Camera view)
        {
            float pitch = Pitch(limits, zoom);
            float height = Mathf.Sin(pitch) * Distance(limits, zoom);
            float back = -Mathf.Cos(pitch) * Distance(limits, zoom);
            float tanV = Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float tanH = tanV * view.aspect;
            var low = new Vector2(float.MaxValue, float.MaxValue);
            var high = new Vector2(float.MinValue, float.MinValue);
            for (int corner = 0; corner < 4; corner++)
            {
                float sideX = (corner & 1) == 0 ? -1f : 1f;
                float sideY = (corner & 2) == 0 ? -1f : 1f;
                float rise = sideY * tanV;
                float dirY = Mathf.Min(-Mathf.Sin(pitch) + rise * Mathf.Cos(pitch), -0.01f);
                float dirZ = Mathf.Cos(pitch) + rise * Mathf.Sin(pitch);
                float reach = -height / dirY;
                var hit = new Vector2(sideX * tanH * reach, back + dirZ * reach);
                low = Vector2.Min(low, hit);
                high = Vector2.Max(high, hit);
            }

            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        public static float MaxZoom(MapCameraConfig limits, Camera view)
        {
            float width = WorldMap25D.MapWidth - limits.edgeMargin * 2f;
            float depth = WorldMap25D.MapHeight - limits.edgeMargin * 2f;
            float low = 0f;
            float high = 1f;
            for (int step = 0; step < limits.fitIterations; step++)
            {
                float mid = (low + high) * 0.5f;
                Rect box = Footprint(limits, mid, view);
                bool fits = box.width <= width && box.height <= depth;
                low = fits ? mid : low;
                high = fits ? high : mid;
            }

            return low;
        }

        public static Vector3 Clamp(Vector3 target, Rect footprint, float margin)
        {
            float halfX = WorldMap25D.MapWidth * 0.5f - margin;
            float halfZ = WorldMap25D.MapHeight * 0.5f - margin;
            return new Vector3(
                ClampAxis(target.x, -halfX - footprint.xMin, halfX - footprint.xMax),
                target.y,
                ClampAxis(target.z, -halfZ - footprint.yMin, halfZ - footprint.yMax)
            );
        }

        public static void Apply(Transform view, Vector3 target, MapCameraConfig limits, float zoom)
        {
            float distance = Distance(limits, zoom);
            float pitch = Pitch(limits, zoom);
            view.position = target + new Vector3(0f, Mathf.Sin(pitch) * distance, -Mathf.Cos(pitch) * distance);
            view.LookAt(target);
        }

        private static float ClampAxis(float value, float low, float high)
        {
            return low > high ? (low + high) * 0.5f : Mathf.Clamp(value, low, high);
        }
    }
}
