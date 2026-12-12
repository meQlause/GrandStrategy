using UnityEngine;

namespace GS.Unity.Map
{
    internal static class MapCameraPose
    {
        private const float EdgeShare = 0.48f;
        private const float MinPitch = 58f;
        private const float MaxPitch = 82f;

        public static Vector3 Clamp(Vector3 target)
        {
            float limitX = WorldMap25D.MapWidth * EdgeShare;
            float limitZ = WorldMap25D.MapHeight * EdgeShare;
            return new Vector3(
                Mathf.Clamp(target.x, -limitX, limitX),
                target.y,
                Mathf.Clamp(target.z, -limitZ, limitZ)
            );
        }

        public static void Apply(Transform view, Vector3 target, MapCameraConfig limits, float zoom)
        {
            float distance = Mathf.Lerp(limits.minDistance, limits.maxDistance, zoom);
            float radians = Mathf.Lerp(MinPitch, MaxPitch, zoom) * Mathf.Deg2Rad;
            view.position = target + new Vector3(0f, Mathf.Sin(radians) * distance, -Mathf.Cos(radians) * distance);
            view.LookAt(target);
        }
    }
}
