namespace GS.Unity.Map
{
    public readonly struct NodeAddress
    {
        public NodeAddress(int level, int tileU, int tileV)
        {
            Level = level;
            TileU = tileU;
            TileV = tileV;
        }

        public int Level { get; }
        public int TileU { get; }
        public int TileV { get; }

        public NodeAddress Child(int index)
        {
            return new NodeAddress(Level + 1, TileU * 2 + (index & 1), TileV * 2 + (index >> 1));
        }
    }
}
