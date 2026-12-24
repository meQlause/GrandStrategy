using System.Collections.Generic;
using GS.Core;

namespace GS.Trade
{
    internal sealed class PairFlows : Forkable
    {
        private HashSet<(string Buyer, string Seller, string Stock)> _bought = new HashSet<(string, string, string)>();

        private HashSet<(string First, string Second)> _traded = new HashSet<(string, string)>();
        private Dictionary<(string Buyer, string Seller), double> _volumes =
            new Dictionary<(string Buyer, string Seller), double>();

        public IEnumerable<KeyValuePair<(string Buyer, string Seller), double>> Volumes => _volumes;

        public IReadOnlyCollection<(string First, string Second)> TradedPairs => _traded;

        public IReadOnlyCollection<(string Buyer, string Seller, string Stock)> BoughtEntries => _bought;

        public void Record(string buyer, string seller, string stockId, double value)
        {
            if (value > 0.0)
            {
                _bought.Add((buyer, seller, stockId));
            }

            bool ordered = string.CompareOrdinal(buyer, seller) <= 0;
            _traded.Add(ordered ? (buyer, seller) : (seller, buyer));
            var route = (buyer, seller);
            _volumes[route] = (_volumes.TryGetValue(route, out double volume) ? volume : 0.0) + value;
        }

        public void Clear()
        {
            _bought.Clear();
            _traded.Clear();
            _volumes.Clear();
        }

        protected override void Rewire(ForkMap map)
        {
            _bought = map.Copy(_bought);
            _traded = map.Copy(_traded);
            _volumes = map.Copy(_volumes);
        }
    }
}
