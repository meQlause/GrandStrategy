using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class TieredColumns : Forkable
    {
        private readonly HistoryRules _rules;
        private List<SampleRow> _recent = new List<SampleRow>();
        private List<SampleRow> _buckets = new List<SampleRow>();
        private List<SampleRow> _yearly = new List<SampleRow>();

        public TieredColumns(HistoryRules rules)
        {
            _rules = rules;
        }

        public IEnumerable<StatSample> Samples(int column) =>
            _yearly.Concat(_buckets).Concat(_recent).Select(row => new StatSample(row.Week, row.Values[column]));

        public void Add(long week, double[] values)
        {
            _recent.Add(new SampleRow(week, values));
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

        protected internal override void Rewire(ForkMap map)
        {
            _recent = map.Copy(_recent, list => list.ToList());
            _buckets = map.Copy(_buckets, list => list.ToList());
            _yearly = map.Copy(_yearly, list => list.ToList());
        }

        private static void Fold(List<SampleRow> from, List<SampleRow> into, int size)
        {
            var mean = new double[from[0].Values.Count];
            for (int column = 0; column < mean.Length; column++)
            {
                double sum = 0.0;
                for (int index = 0; index < size; index++)
                {
                    sum += from[index].Values[column];
                }

                mean[column] = sum / size;
            }

            long week = from[0].Week;
            from.RemoveRange(0, size);
            into.Add(new SampleRow(week, mean));
        }
    }
}
