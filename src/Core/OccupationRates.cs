namespace GS.Core
{
    public sealed class OccupationRates
    {
        public OccupationRates(double efficiency, double annexEfficiency, double levy)
        {
            Efficiency = efficiency;
            AnnexEfficiency = annexEfficiency;
            Levy = levy;
        }

        public double Efficiency { get; }

        public double AnnexEfficiency { get; }

        public double Levy { get; }
    }
}
