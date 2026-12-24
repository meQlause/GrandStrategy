using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class Allocation : Forkable
    {
        private Dictionary<string, double> _used = new Dictionary<string, double>();
        private Dictionary<string, double> _pending = new Dictionary<string, double>();
        private Dictionary<string, double> _scales = new Dictionary<string, double>();
        private Dictionary<string, double> _withheld = new Dictionary<string, double>();

        public IReadOnlyDictionary<string, double> Totals => _used;

        public void Clear()
        {
            _used.Clear();
            _pending.Clear();
            _scales.Clear();
            _withheld.Clear();
        }

        public void ScalePool(string stockId, double factor)
        {
            _scales[stockId] = Math.Max(0.0, factor);
        }

        public void Withhold(string stockId, double share)
        {
            _withheld[stockId] = Math.Clamp(share, 0.0, 1.0);
        }

        public double PoolScale(string stockId)
        {
            return _scales.TryGetValue(stockId, out double factor) ? factor : 1.0;
        }

        public void Defer(string stockId, double amount)
        {
            _pending[stockId] = (_pending.TryGetValue(stockId, out double queued) ? queued : 0.0) + amount;
        }

        public void Settle(StockLedger ledger)
        {
            StockLedger checkedLedger = ledger ?? throw new ArgumentNullException(nameof(ledger));
            foreach (KeyValuePair<string, double> output in _pending)
            {
                checkedLedger.Add(output.Key, output.Value);
            }

            _pending.Clear();
        }

        public double Available(StockLedger ledger, string stockId)
        {
            StockLedger checkedLedger = ledger ?? throw new ArgumentNullException(nameof(ledger));
            double used = _used.TryGetValue(stockId, out double claimed) ? claimed : 0.0;
            double pool = checkedLedger.Get(stockId) * PoolScale(stockId);
            double open = _withheld.TryGetValue(stockId, out double share) ? pool * (1.0 - share) : pool;
            return Math.Max(0.0, open - used);
        }

        public void Claim(string stockId, double amount)
        {
            _used[stockId] = (_used.TryGetValue(stockId, out double claimed) ? claimed : 0.0) + amount;
        }

        protected internal override void Rewire(ForkMap map)
        {
            _used = map.Copy(_used);
            _pending = map.Copy(_pending);
            _scales = map.Copy(_scales);
            _withheld = map.Copy(_withheld);
        }
    }
}
