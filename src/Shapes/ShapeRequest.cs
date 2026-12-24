namespace GS.Shapes
{
    public sealed class ShapeRequest
    {
        public ShapeRequest(int seed, int detail, int budget = 0)
        {
            Seed = seed;
            Detail = detail;
            Budget = budget;
        }

        public int Seed { get; }
        public int Detail { get; }
        public int Budget { get; }
    }
}
