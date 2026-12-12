using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Core;
using GS.Sim;
using GS.Trade;

namespace GS.Console
{
    internal sealed class TradeColumns
    {
        private static readonly string[] PerStock =
        {
            "import",
            "export",
            "tariff",
            "reserve",
            "reserve_target",
            "price",
            "world",
        };

        private readonly List<string> _stockIds;
        private readonly List<string> _countryIds;
        private readonly Dictionary<string, double> _previous = new Dictionary<string, double>();

        public TradeColumns(IEnumerable<string> stockIds, IEnumerable<string> countryIds)
        {
            _stockIds = stockIds.ToList();
            _countryIds = countryIds.ToList();
        }

        public string Header()
        {
            IEnumerable<string> stocks = PerStock.SelectMany(kind => _stockIds.Select(id => kind + "_" + id));
            string relations = string.Concat(_countryIds.Select(id => ",rel_" + id));
            return string.Join(",", stocks)
                + ",trade_balance,tariff_revenue,price_level,price_index,inflation"
                + relations;
        }

        public IEnumerable<string> Cells(CountrySnapshot country)
        {
            TradeReading trade = country.Trade;
            foreach (Func<StockView, double> fetch in Fetches())
            {
                foreach (string id in _stockIds)
                {
                    yield return Format(fetch(trade.Stocks[id]));
                }
            }

            yield return Format(trade.Balance);
            yield return Format(trade.Customs);
            yield return Format(country.Finance.PriceLevel);
            yield return Format(trade.PriceIndex);
            yield return Format(Inflation(country.CountryId, trade.PriceIndex));
            foreach (string id in _countryIds)
            {
                yield return trade.Relations.TryGetValue(id, out RelationReading? reading)
                    ? Format(reading.Value)
                    : string.Empty;
            }
        }

        private static string Format(double value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }

        private static IEnumerable<Func<StockView, double>> Fetches()
        {
            yield return view => view.Imports;
            yield return view => view.Exports;
            yield return view => view.Parts.Tariff - 1.0;
            yield return view => view.Reserve.Cover;
            yield return view => view.Reserve.Target;
            yield return view => view.Parts.Domestic;
            yield return view => view.Parts.World;
        }

        private double Inflation(string countryId, double index)
        {
            double before = _previous.TryGetValue(countryId, out double known) ? known : index;
            _previous[countryId] = index;
            return (index / before) - 1.0;
        }
    }
}
