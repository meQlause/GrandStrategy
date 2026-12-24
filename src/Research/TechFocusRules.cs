using System.Collections.Generic;
using Needs = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Research
{
    public sealed class TechFocusRules
    {
        public TechFocusRules(IReadOnlyList<double> weights, IReadOnlyDictionary<string, Needs> needs)
        {
            Weights = weights;
            Needs = needs;
        }

        public IReadOnlyList<double> Weights { get; }

        public IReadOnlyDictionary<string, Needs> Needs { get; }

        public int ReviewYears { get; set; }

        public int Picks { get; set; }

        public double Taste { get; set; }

        public double Habit { get; set; }
    }
}
