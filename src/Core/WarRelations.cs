namespace GS.Core
{
    public sealed class WarRelations
    {
        public WarRelations(double declare, double perMonth)
        {
            Declare = declare;
            PerMonth = perMonth;
        }

        public double Declare { get; }

        public double PerMonth { get; }
    }
}
