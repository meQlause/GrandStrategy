using UnityEngine;

namespace GS.Unity.Map
{
    internal struct CrisisPose
    {
        public Vector3 Spot;
        public float Yaw;
        public float Size;
        public float Roll;
        public float Hop;
        public bool IsShaded;

        public Quaternion Rotation => Quaternion.Euler(0f, Yaw, Roll);

        public static float YawAlong(Vector2 heading) => Mathf.Atan2(-heading.y, heading.x) * Mathf.Rad2Deg;

        public static float YawFacing(Vector2 heading) => Mathf.Atan2(heading.x, heading.y) * Mathf.Rad2Deg;
    }
}
