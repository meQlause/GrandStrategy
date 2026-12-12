namespace GS.Core
{
    public sealed class MigrationStocks
    {
        public MigrationStocks(string poolId, string educationId, double half, double tolerance)
        {
            PoolId = poolId;
            EducationId = educationId;
            Half = half;
            Tolerance = tolerance;
        }

        public string PoolId { get; }

        public string EducationId { get; }

        public double Half { get; }

        public double Tolerance { get; }

        public double Educated(double schooling)
        {
            double level = System.Math.Max(0.0, schooling);
            return level / (level + Half);
        }

        public double Integration(double pool, double population)
        {
            double share = population > 0.0 ? pool / population : 0.0;
            return 1.0 - System.Math.Min(1.0, share / Tolerance);
        }
    }
}
