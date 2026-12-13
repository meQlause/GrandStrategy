namespace GS.Society
{
    internal sealed class StabilityBlend
    {
        public StabilityBlend(double previous, double target, double share)
        {
            Previous = previous;
            Target = target;
            Share = share;
        }

        public double Previous { get; }

        public double Target { get; }

        public double Share { get; }

        public double Value => Previous + (Share * (Target - Previous));
    }
}
