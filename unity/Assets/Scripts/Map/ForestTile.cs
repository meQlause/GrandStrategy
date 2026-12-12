namespace GS.Unity.Map
{
    public readonly struct ForestTile
    {
        public ForestTile(float x, float z, int group, float distSq)
        {
            X = x;
            Z = z;
            Group = group;
            DistSq = distSq;
        }

        public float X { get; }
        public float Z { get; }
        public int Group { get; }
        public float DistSq { get; }
    }
}
