namespace GS.Research
{
    public sealed class ResearchInput
    {
        public ResearchInput(double educated, double money, double abroad, double periodShare)
        {
            Educated = educated;
            Money = money;
            Abroad = abroad;
            PeriodShare = periodShare;
        }

        public double Educated { get; }

        public double Money { get; }

        public double Abroad { get; }

        public double PeriodShare { get; }

        public double ComputeBoost { get; private set; }

        public ResearchInput WithCompute(double computeBoost)
        {
            return new ResearchInput(Educated, Money, Abroad, PeriodShare) { ComputeBoost = computeBoost };
        }
    }
}
