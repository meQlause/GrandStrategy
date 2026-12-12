namespace GS.Core
{
    public sealed class Aspiration
    {
        public Aspiration(double subsistence, double standard)
        {
            Subsistence = subsistence;
            Standard = standard;
        }

        public double Subsistence { get; }

        public double Standard { get; }
    }
}
