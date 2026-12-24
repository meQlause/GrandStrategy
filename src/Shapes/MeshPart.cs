namespace GS.Shapes
{
    internal readonly struct MeshPart
    {
        public MeshPart(int start, int count, float reach)
        {
            Start = start;
            Count = count;
            Reach = reach;
        }

        public int Start { get; }
        public int Count { get; }
        public float Reach { get; }
    }
}
