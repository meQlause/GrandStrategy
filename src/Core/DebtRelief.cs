namespace GS.Core
{
    public sealed class DebtRelief
    {
        public DebtRelief(double debtCut, double trustPenalty, double mint = 0.0)
        {
            DebtCut = debtCut;
            TrustPenalty = trustPenalty;
            Mint = mint;
        }

        public double DebtCut { get; }

        public double TrustPenalty { get; }

        public double Mint { get; }

        public double LoanShare { get; private set; }

        public double TrustBonus { get; private set; }

        public double StabilityPenalty { get; private set; }

        public DebtRelief WithLoan(double loanShare, double trustBonus, double stabilityPenalty)
        {
            return new DebtRelief(DebtCut, TrustPenalty, Mint)
            {
                LoanShare = loanShare,
                TrustBonus = trustBonus,
                StabilityPenalty = stabilityPenalty,
            };
        }
    }
}
