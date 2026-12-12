using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class ReserveRules
    {
        public ReserveRules(IReadOnlyList<double> months, double fill, double cheapBelow, Amounts storage)
        {
            Storage = storage;
            Months = months;
            Fill = fill;
            CheapBelow = cheapBelow;
        }

        public Amounts Storage { get; }

        public IReadOnlyList<double> Months { get; }

        public double Fill { get; }

        public double CheapBelow { get; }
    }
}
