using UnityEngine;

namespace GS.Unity.Map
{
    public readonly struct ForestTile
    {
        public ForestTile(Vector2 position, int group, float distSq, float roll)
        {
            X = position.x;
            Z = position.y;
            Group = group;
            DistSq = distSq;
            Roll = roll;
        }

        public float X { get; }
        public float Z { get; }
        public int Group { get; }
        public float DistSq { get; }
        public float Roll { get; }
    }
}
