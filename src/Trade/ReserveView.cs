namespace GS.Trade
{
    public sealed class ReserveView
    {
        public ReserveView(double cover, double target)
        {
            Cover = cover;
            Target = target;
        }

        public double Cover { get; }

        public double Target { get; }
    }
}
