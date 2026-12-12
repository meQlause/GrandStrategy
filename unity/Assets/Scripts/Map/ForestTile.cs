using UnityEngine;

namespace GS.Unity.Map
{
    public readonly struct ForestTile
    {
        public ForestTile(Vector2 position, int group, float distSq)
        {
            X = position.x;
            Z = position.y;
            Group = group;
            DistSq = distSq;
        }

        public float X { get; }
        public float Z { get; }
        public int Group { get; }
        public float DistSq { get; }
    }
}
