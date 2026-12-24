using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    internal sealed class HistoryCohort : Forkable
    {
        private readonly string[] _stockIds;
        private List<Country> _members = new List<Country>();
        private TieredColumns _columns;

        public HistoryCohort(HistoryRules rules, string[] stockIds)
        {
            _columns = new TieredColumns(rules);
            _stockIds = stockIds;
        }

        public bool IsOpen { get; private set; } = true;

        public int Add(Country country)
        {
            _members.Add(country);
            return _members.Count - 1;
        }

        public void Record(long week)
        {
            var values = new double[_members.Count * _stockIds.Length];
            for (int index = 0; index < values.Length; index++)
            {
                string stockId = _stockIds[index % _stockIds.Length];
                values[index] = _members[index / _stockIds.Length].Ledger.Get(stockId);
            }

            _columns.Add(week, values);
            IsOpen = false;
        }

        public IEnumerable<StatSample> Read(int row, string stockId)
        {
            int column = Array.IndexOf(_stockIds, stockId);
            return column < 0
                ? throw new KeyNotFoundException(stockId)
                : _columns.Samples((row * _stockIds.Length) + column);
        }

        protected override void Rewire(ForkMap map)
        {
            _members = map.Copy(_members, list => list.ConvertAll(item => map.Fork(item)));
            _columns = map.Fork(_columns);
        }
    }
}
