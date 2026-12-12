namespace GS.Core
{
    public sealed class NuclearPayload
    {
        public NuclearPayload(double warheads, double soot, double falloutSpread)
        {
            Warheads = warheads;
            Soot = soot;
            FalloutSpread = falloutSpread;
        }

        public static NuclearPayload None { get; } = new NuclearPayload(0.0, 0.0, 0.0);

        public double Warheads { get; }

        public double Soot { get; }

        public double FalloutSpread { get; }
    }
}
