namespace GS.Core
{
    public sealed class AiUbiLevel
    {
        public AiUbiLevel(double gdpShare, double workSecurity)
        {
            GdpShare = gdpShare;
            WorkSecurity = workSecurity;
        }

        public double GdpShare { get; }

        public double WorkSecurity { get; }
    }
}
