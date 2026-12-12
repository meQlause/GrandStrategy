namespace GS.Actors
{
    public sealed class Stance
    {
        public Stance(double direction, double delayScale)
        {
            Direction = direction;
            DelayScale = delayScale;
        }

        public double Direction { get; }

        public double DelayScale { get; }
    }
}
