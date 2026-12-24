using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Book = System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, double>>;

namespace GS.Trade
{
    internal sealed class PartnerBook : Forkable
    {
        private Book _year = new Book();
        private Book _last = new Book();

        public PartnerBook Clone()
        {
            return new PartnerBook { _year = Copy(_year), _last = Copy(_last) };
        }

        public void Absorb(PairFlows flows)
        {
            foreach (KeyValuePair<(string Buyer, string Seller), double> volume in flows.Volumes)
            {
                Add(volume.Key.Buyer, volume.Key.Seller, volume.Value);
                Add(volume.Key.Seller, volume.Key.Buyer, volume.Value);
            }
        }

        public void CloseYear()
        {
            _last = _year;
            _year = new Book();
        }

        public IReadOnlyList<string> Top(string countryId, int count)
        {
            if (!_last.TryGetValue(countryId, out Dictionary<string, double>? partners))
            {
                return new List<string>();
            }

            return partners
                .OrderByDescending(item => item.Value)
                .ThenBy(item => item.Key, StringComparer.Ordinal)
                .Take(count)
                .Select(item => item.Key)
                .ToList();
        }

        public IReadOnlyList<(string Country, double Share)> Shares(string countryId, int count)
        {
            if (!_last.TryGetValue(countryId, out Dictionary<string, double>? partners))
            {
                return new List<(string, double)>();
            }

            double total = partners.Values.Sum();
            return Top(countryId, count).Select(id => (id, total > 0.0 ? partners[id] / total : 0.0)).ToList();
        }

        public double Exposure(string countryId, Func<string, bool> isFlagged)
        {
            if (!_last.TryGetValue(countryId, out Dictionary<string, double>? partners))
            {
                _year.TryGetValue(countryId, out partners);
            }

            if (partners == null || partners.Count == 0)
            {
                return 0.0;
            }

            double total = 0.0;
            double flagged = 0.0;
            foreach (KeyValuePair<string, double> item in partners)
            {
                total += item.Value;
                if (isFlagged(item.Key))
                {
                    flagged += item.Value;
                }
            }

            return total > 0.0 ? flagged / total : 0.0;
        }

        protected override void Rewire(ForkMap map)
        {
            _year = map.CopyEach(_year, map.Copy);
            _last = map.CopyEach(_last, map.Copy);
        }

        private static Book Copy(Book source)
        {
            return source.ToDictionary(item => item.Key, item => new Dictionary<string, double>(item.Value));
        }

        private void Add(string owner, string partner, double value)
        {
            if (!_year.TryGetValue(owner, out Dictionary<string, double>? partners))
            {
                partners = new Dictionary<string, double>();
                _year[owner] = partners;
            }

            partners[partner] = (partners.TryGetValue(partner, out double sum) ? sum : 0.0) + value;
        }
    }
}
