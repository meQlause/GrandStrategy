namespace GS.Sim
{
    internal sealed class MigrationRoute
    {
        public MigrationRoute(MigrationNode origin, MigrationNode target, double wanted, string cause)
        {
            Origin = origin;
            Target = target;
            Wanted = wanted;
            Cause = cause;
        }

        public MigrationNode Origin { get; }

        public MigrationNode Target { get; }

        public double Wanted { get; }

        public string Cause { get; }

        public double Accepted { get; set; }
    }
}
