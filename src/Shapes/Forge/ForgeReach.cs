namespace GS.Shapes
{
    internal sealed class ForgeReach
    {
        public ForgeReach(float from, float share)
        {
            From = from;
            Share = share;
        }

        public float From { get; }
        public float Share { get; }
    }
}
