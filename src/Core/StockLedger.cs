using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class StockLedger : Forkable
    {
        private Dictionary<string, double> _quantities;

        public StockLedger()
        {
            _quantities = new Dictionary<string, double>();
        }

        private StockLedger(Dictionary<string, double> quantities)
        {
            _quantities = new Dictionary<string, double>(quantities);
        }

        public StockLedger Clone()
        {
            return new StockLedger(_quantities);
        }

        public void CopyFrom(StockLedger source)
        {
            StockLedger checkedSource = source ?? throw new ArgumentNullException(nameof(source));
            _quantities.Clear();
            foreach (KeyValuePair<string, double> item in checkedSource._quantities)
            {
                _quantities[item.Key] = item.Value;
            }
        }

        public double Get(string stockId)
        {
            return _quantities.TryGetValue(stockId, out double quantity) ? quantity : 0.0;
        }

        public void Add(string stockId, double amount)
        {
            RequireValid(amount);
            _quantities[stockId] = Get(stockId) + amount;
        }

        public double Remove(string stockId, double amount)
        {
            RequireValid(amount);
            double taken = Math.Min(Get(stockId), amount);
            _quantities[stockId] = Get(stockId) - taken;
            return taken;
        }

        public void Clear(string stockId)
        {
            _quantities.Remove(stockId);
        }

        protected internal override void Rewire(ForkMap map)
        {
            _quantities = map.Copy(_quantities);
        }

        private static void RequireValid(double amount)
        {
            if (!(amount >= 0.0) || double.IsInfinity(amount))
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "amount must be finite and not negative");
            }
        }
    }
}
