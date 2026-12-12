namespace GS.Core
{
    public sealed class RelationStart
    {
        public RelationStart(double initial, double baseline)
        {
            Initial = initial;
            Baseline = baseline;
        }

        public double Initial { get; }

        public double Baseline { get; }
    }
}
