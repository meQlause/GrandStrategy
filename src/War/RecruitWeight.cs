namespace GS.War
{
    public sealed class RecruitWeight
    {
        public RecruitWeight(double share, double factor)
        {
            Share = share;
            Factor = factor;
        }

        public double Share { get; }

        public double Factor { get; }
    }
}
