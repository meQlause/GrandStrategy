using System;
using System.Collections.Generic;
using Coverage = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class CoverageTracker : Forkable
    {
        private Dictionary<string, double> _sums;
        private int _samples;

        public CoverageTracker()
        {
            _sums = new Dictionary<string, double>();
        }

        private CoverageTracker(CoverageTracker source)
        {
            _sums = new Dictionary<string, double>(source._sums);
            _samples = source._samples;
        }

        public CoverageTracker Clone()
        {
            return new CoverageTracker(this);
        }

        public void Record(Coverage coverage)
        {
            foreach (KeyValuePair<string, double> item in coverage ?? throw new ArgumentNullException(nameof(coverage)))
            {
                _sums[item.Key] = (_sums.TryGetValue(item.Key, out double total) ? total : 0.0) + item.Value;
            }

            _samples++;
        }

        public double Average(string stockId)
        {
            return _samples > 0 && _sums.TryGetValue(stockId, out double total) ? total / _samples : 0.0;
        }

        public void Reset()
        {
            _sums.Clear();
            _samples = 0;
        }

        protected internal override void Rewire(ForkMap map)
        {
            _sums = map.Copy(_sums);
        }
    }
}
