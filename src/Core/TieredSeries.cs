using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class TieredSeries
    {
        private readonly HistoryRules _rules;
        private readonly List<StatSample> _recent = new List<StatSample>();
        private readonly List<StatSample> _buckets = new List<StatSample>();
        private readonly List<StatSample> _yearly = new List<StatSample>();

        public TieredSeries(HistoryRules rules)
        {
            _rules = rules;
        }

        public int Count => _yearly.Count + _buckets.Count + _recent.Count;

        public IEnumerable<StatSample> Samples => _yearly.Concat(_buckets).Concat(_recent);

        public void Add(long week, double value)
        {
            _recent.Add(new StatSample(week, value));
            if (_recent.Count > _rules.RecentWeeks)
            {
                Fold(_recent, _buckets, _rules.BucketWeeks);
            }

            int perYear = TickScheduler.WeeksPerYear / _rules.BucketWeeks;
            if (_buckets.Count > _rules.BucketYears * perYear)
            {
                Fold(_buckets, _yearly, perYear);
            }
        }

        private static void Fold(List<StatSample> from, List<StatSample> into, int size)
        {
            long week = from[0].Week;
            double sum = 0.0;
            for (int index = 0; index < size; index++)
            {
                sum += from[index].Value;
            }

            from.RemoveRange(0, size);
            into.Add(new StatSample(week, sum / size));
        }
    }
}
