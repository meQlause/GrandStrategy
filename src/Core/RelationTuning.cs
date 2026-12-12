namespace GS.Core
{
    public sealed class RelationTuning
    {
        public RelationTuning(double driftRate, double costScale, double highTariff, double grudge)
        {
            DriftRate = driftRate;
            CostScale = costScale;
            HighTariff = highTariff;
            Grudge = grudge;
        }

        public double DriftRate { get; }

        public double CostScale { get; }

        public double HighTariff { get; }

        public double Grudge { get; }
    }
}
