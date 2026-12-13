using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct SpawnSpot
    {
        public SpawnSpot(Vector3 position, float yaw, float scale)
        {
            Position = position;
            Yaw = yaw;
            Scale = scale;
        }

        public Vector3 Position { get; }
        public float Yaw { get; }
        public float Scale { get; }
    }
}
