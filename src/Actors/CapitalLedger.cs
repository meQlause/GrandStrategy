using System.Collections.Generic;

namespace GS.Actors
{
    public sealed class CapitalLedger
    {
        private readonly Dictionary<string, double> _totals = new Dictionary<string, double>();

        public IReadOnlyDictionary<string, double> Totals => _totals;

        public void Record(string reason, double delta)
        {
            if (delta == 0.0)
            {
                return;
            }

            _totals[reason] = (_totals.TryGetValue(reason, out double known) ? known : 0.0) + delta;
        }
    }
}
