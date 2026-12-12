namespace GS.Sim
{
    internal sealed class StreamKey
    {
        public StreamKey(long seed, int year, int index)
        {
            Seed = seed;
            Year = year;
            Index = index;
        }

        public long Seed { get; }

        public int Year { get; }

        public int Index { get; }
    }
}
