using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal sealed class HistoryBook
    {
        private readonly HistoryRules _rules;
        private readonly List<(Country Country, TieredSeries[] Series)> _rows;
        private readonly HashSet<string> _registered = new HashSet<string>();
        private readonly IReadOnlyList<StockDefinition> _stocks;
        private readonly string[] _stockIds;
        private readonly Dictionary<(string Country, string Stock), TieredSeries> _series =
            new Dictionary<(string, string), TieredSeries>();

        public HistoryBook(HistoryRules rules, ContentSet content)
        {
            _rules = rules;
            _rows = new List<(Country, TieredSeries[])>();
            _stocks = content.Stocks;
            _stockIds = content.Stocks.Select(stock => stock.StockId).ToArray();
            foreach (Country country in content.Countries)
            {
                Register(country);
            }
        }

        public void Register(Country country)
        {
            if (!_registered.Add(country.CountryId))
            {
                return;
            }

            var row = new TieredSeries[_stockIds.Length];
            for (int index = 0; index < _stocks.Count; index++)
            {
                var series = new TieredSeries(_rules);
                row[index] = series;
                _series[(country.CountryId, _stockIds[index])] = series;
            }

            _rows.Add((country, row));
        }

        public void Record(long week)
        {
            for (int countryIndex = 0; countryIndex < _rows.Count; countryIndex++)
            {
                (Country country, TieredSeries[] series) = _rows[countryIndex];
                for (int stockIndex = 0; stockIndex < _stockIds.Length; stockIndex++)
                {
                    series[stockIndex].Add(week, country.Ledger.Get(_stockIds[stockIndex]));
                }
            }
        }

        public IEnumerable<StatSample> Read(string countryId, string stockId)
        {
            return _series[(countryId, stockId)].Samples;
        }
    }
}
