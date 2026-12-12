namespace GS.Core
{
    public sealed class MigrationTie
    {
        public MigrationTie(double relation, double distance)
        {
            Relation = relation;
            Distance = distance;
        }

        public double Relation { get; }

        public double Distance { get; }
    }
}
