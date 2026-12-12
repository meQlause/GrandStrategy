namespace GS.Core
{
    public sealed class DamageRates
    {
        public DamageRates(double capture, double repair, double decay)
        {
            Capture = capture;
            Repair = repair;
            Decay = decay;
        }

        public double Capture { get; }

        public double Repair { get; }

        public double Decay { get; }
    }
}
