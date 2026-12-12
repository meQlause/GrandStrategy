namespace GS.Core
{
    public sealed class IncomeShares
    {
        public IncomeShares(double wage, double retain, double idle)
        {
            Wage = wage;
            Retain = retain;
            Idle = idle;
        }

        public double Wage { get; }

        public double Retain { get; }

        public double Idle { get; }
    }
}
