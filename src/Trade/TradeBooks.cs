using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Trade
{
    internal sealed class TradeBooks : Forkable
    {
        public Dictionary<string, double> Imports { get; private set; } = new Dictionary<string, double>();

        public Dictionary<string, double> Exports { get; private set; } = new Dictionary<string, double>();

        public Dictionary<string, double> Shipped { get; private set; } = new Dictionary<string, double>();

        public double Customs { get; private set; }

        public double Duty { get; private set; }

        public double Turnover => Imports.Values.Sum() + Exports.Values.Sum();

        public void Levy(double amount) => Duty += amount;

        public void Buy(string stockId, double value, double customs)
        {
            Imports[stockId] = ValueOf(Imports, stockId) + value;
            Customs += customs;
        }

        public void Sell(string stockId, double value, double amount)
        {
            Shipped[stockId] = ValueOf(Shipped, stockId) + amount;
            Exports[stockId] = ValueOf(Exports, stockId) + value;
        }

        public void Clear()
        {
            Imports.Clear();
            Exports.Clear();
            Shipped.Clear();
            Customs = 0.0;
            Duty = 0.0;
        }

        public void Add(TradeBooks other)
        {
            foreach (KeyValuePair<string, double> item in other.Imports)
            {
                Imports[item.Key] = ValueOf(Imports, item.Key) + item.Value;
            }

            foreach (KeyValuePair<string, double> item in other.Exports)
            {
                Exports[item.Key] = ValueOf(Exports, item.Key) + item.Value;
            }

            Customs += other.Customs;
        }

        public TradeBooks Copy()
        {
            var copy = new TradeBooks();
            copy.Add(this);
            return copy;
        }

        public double ImportOf(string stockId)
        {
            return ValueOf(Imports, stockId);
        }

        public double ExportOf(string stockId)
        {
            return ValueOf(Exports, stockId);
        }

        public double ShippedOf(string stockId)
        {
            return ValueOf(Shipped, stockId);
        }

        protected override void Rewire(ForkMap map)
        {
            Imports = map.Copy(Imports);
            Exports = map.Copy(Exports);
            Shipped = map.Copy(Shipped);
        }

        private static double ValueOf(Dictionary<string, double> values, string stockId)
        {
            return values.TryGetValue(stockId, out double value) ? value : 0.0;
        }
    }
}
