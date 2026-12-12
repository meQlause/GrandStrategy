namespace GS.Core
{
    public sealed class AiProgramLevel
    {
        public AiProgramLevel(double gdpShare, double capacityFactor)
        {
            GdpShare = gdpShare;
            CapacityFactor = capacityFactor;
        }

        public double GdpShare { get; }

        public double CapacityFactor { get; }
    }
}
