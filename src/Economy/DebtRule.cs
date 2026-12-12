using System;

namespace GS.Economy
{
    internal static class DebtRule
    {
        public static TreasuryPosition Settle(TreasuryPosition before, double deficit, double cap, bool canBorrow)
        {
            if (deficit >= 0.0)
            {
                double drawn = Math.Min(before.Reserve, deficit);
                double shortfall = deficit - drawn;
                double borrowed = canBorrow ? shortfall : 0.0;
                double unpaid = canBorrow ? 0.0 : shortfall;
                return new TreasuryPosition(before.Debt + borrowed, before.Reserve - drawn, 0.0, unpaid);
            }

            double repaid = Math.Min(before.Debt, -deficit);
            double kept = before.Reserve + (-deficit - repaid);
            double overflow = Math.Max(0.0, kept - cap);
            return new TreasuryPosition(before.Debt - repaid, kept - overflow, overflow, 0.0);
        }
    }
}
