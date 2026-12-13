using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    public sealed class PolicyProjection
    {
        public PolicyProjection(int months, int delay, Amounts baseline, Amounts changed)
        {
            HorizonMonths = months;
            DelayMonths = delay;
            Baseline = baseline;
            Changed = changed;
        }

        public int HorizonMonths { get; }

        public int DelayMonths { get; }

        public Amounts Baseline { get; }

        public Amounts Changed { get; }
    }
}
