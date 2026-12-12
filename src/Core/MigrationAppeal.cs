namespace GS.Core
{
    public sealed class MigrationAppeal
    {
        public MigrationAppeal(double total, string cause)
        {
            Total = total;
            Cause = cause;
        }

        public double Total { get; }

        public string Cause { get; }
    }
}
