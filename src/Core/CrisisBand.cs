namespace GS.Core
{
    public sealed class CrisisBand
    {
        public CrisisBand(double enterBelow, double exitAbove)
        {
            EnterBelow = enterBelow;
            ExitAbove = exitAbove;
        }

        public double EnterBelow { get; }

        public double ExitAbove { get; }

        public bool Next(double trust, bool isInCrisis)
        {
            return isInCrisis ? trust <= ExitAbove : trust < EnterBelow;
        }
    }
}
