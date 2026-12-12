namespace GS.Core
{
    public sealed class TransitionCurves
    {
        public TransitionCurves(DeclineCurve cost, DeclineCurve schooling, DeclineCurve prosperity)
        {
            Cost = cost;
            Schooling = schooling;
            Prosperity = prosperity;
        }

        public DeclineCurve Cost { get; }

        public DeclineCurve Schooling { get; }

        public DeclineCurve Prosperity { get; }
    }
}
