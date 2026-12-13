using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    public sealed class PolicyProjection
    {
        public PolicyProjection(int years, int delay, Amounts baseline, Amounts changed)
        {
            HorizonYears = years;
            DelayMonths = delay;
            Baseline = baseline;
            Changed = changed;
        }

        public int HorizonYears { get; }

        public int DelayMonths { get; }

        public Amounts Baseline { get; }

        public Amounts Changed { get; }
    }
}
