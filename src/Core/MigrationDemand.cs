namespace GS.Core
{
    public sealed class MigrationDemand
    {
        public MigrationDemand(double wanted, double educated)
        {
            Wanted = wanted;
            Educated = educated;
        }

        public double Wanted { get; }

        public double Educated { get; }
    }
}
