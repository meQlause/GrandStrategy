namespace GS.Economy
{
    internal sealed class TreasuryPosition
    {
        public TreasuryPosition(double debt, double reserve, double overflow, double unpaid)
        {
            Debt = debt;
            Reserve = reserve;
            Overflow = overflow;
            Unpaid = unpaid;
        }

        public double Debt { get; }

        public double Reserve { get; }

        public double Overflow { get; }

        public double Unpaid { get; }
    }
}
