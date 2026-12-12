namespace GS.War
{
    public sealed class BattleResult
    {
        public BattleResult(double balanceShift, double lossesA, double lossesB)
        {
            BalanceShift = balanceShift;
            LossesA = lossesA;
            LossesB = lossesB;
        }

        public double BalanceShift { get; }

        public double LossesA { get; }

        public double LossesB { get; }
    }
}
