using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal sealed class HistoryBook : Forkable
    {
        private readonly HistoryRules _rules;
        private readonly string[] _stockIds;
        private List<HistoryCohort> _cohorts = new List<HistoryCohort>();
        private Dictionary<string, (HistoryCohort Cohort, int Row)> _places =
            new Dictionary<string, (HistoryCohort, int)>();

        public HistoryBook(HistoryRules rules, ContentSet content, IReadOnlyList<Country> countries)
        {
            _rules = rules;
            _stockIds = content.Stocks.Select(stock => stock.StockId).ToArray();
            foreach (Country country in countries)
            {
                Register(country);
            }
        }

        public void Register(Country country)
        {
            if (_places.ContainsKey(country.CountryId))
            {
                return;
            }

            HistoryCohort cohort = OpenCohort();
            _places[country.CountryId] = (cohort, cohort.Add(country));
        }

        public void Record(long week)
        {
            foreach (HistoryCohort cohort in _cohorts)
            {
                cohort.Record(week);
            }
        }

        public IEnumerable<StatSample> Read(string countryId, string stockId)
        {
            (HistoryCohort cohort, int row) = _places[countryId];
            return cohort.Read(row, stockId);
        }

        protected override void Rewire(ForkMap map)
        {
            _cohorts = map.Copy(_cohorts, list => list.ConvertAll(item => map.Fork(item)));
            _places = map.CopyEach(_places, place => (map.Fork(place.Cohort), place.Row));
        }

        private HistoryCohort OpenCohort()
        {
            if (_cohorts.Count == 0 || !_cohorts[_cohorts.Count - 1].IsOpen)
            {
                _cohorts.Add(new HistoryCohort(_rules, _stockIds));
            }

            return _cohorts[_cohorts.Count - 1];
        }
    }
}
