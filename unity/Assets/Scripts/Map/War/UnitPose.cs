using UnityEngine;

namespace GS.Unity.Map
{
    internal struct UnitPose
    {
        public Vector3 Position;
        public Vector2 Heading;
        public float Length;
        public float Pitch;
        public float Roll;
        public float Altitude;
        public bool IsFree;

        public Quaternion Rotation
        {
            get
            {
                float yaw = Mathf.Atan2(-Heading.y, Heading.x) * Mathf.Rad2Deg;
                return Quaternion.Euler(0f, yaw, 0f)
                    * Quaternion.AngleAxis(Pitch, Vector3.forward)
                    * Quaternion.AngleAxis(Roll, Vector3.right);
            }
        }
    }
}
