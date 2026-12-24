using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Actors
{
    public sealed class CapitalLedger : Forkable
    {
        private Dictionary<string, double> _totals = new Dictionary<string, double>();

        public IReadOnlyDictionary<string, double> Totals => _totals;

        public void Record(string reason, double delta)
        {
            if (delta == 0.0)
            {
                return;
            }

            _totals[reason] = (_totals.TryGetValue(reason, out double known) ? known : 0.0) + delta;
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _totals = forks.Copy(_totals);
        }
    }
}
