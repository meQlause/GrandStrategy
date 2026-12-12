namespace GS.Core
{
    public sealed class PolicyCosts
    {
        public PolicyCosts(PowerEnds delay, PowerEnds scale)
        {
            DelayMonths = delay;
            CostScale = scale;
        }

        public PowerEnds DelayMonths { get; }

        public PowerEnds CostScale { get; }
    }
}
