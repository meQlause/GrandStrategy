using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Line = GS.Core.PairedSeries<GS.Sim.ChartPoint>;
using Series = System.Collections.Generic.IReadOnlyList<GS.Sim.ChartPoint>;

namespace GS.Sim
{
    internal sealed class ChartBook : Forkable
    {
        private const int FrontWeeks = 26;

        private Dictionary<(string Country, string Metric), Line> _series = new Dictionary<(string, string), Line>();

        public Series Read(string countryId, string metric) =>
            _series.TryGetValue((countryId, metric), out Line? found) ? found : (Series)Array.Empty<ChartPoint>();

        public void RecordYear(YearSnapshotEventArgs args, IReadOnlyList<Country> live, ModelSet models)
        {
            foreach (CountrySnapshot snap in args.Countries)
            {
                RecordCountry(args.Year, snap, models.Dollars);
            }

            foreach (Country country in live)
            {
                Add((country.CountryId, ChartKeys.Young), args.Year, country.Age.Young);
                RecordProvinces(args.Year, country.CountryId, models);
            }

            Add((ChartKeys.World, ChartKeys.Co2), args.Year, args.Climate.Co2);
            Add((ChartKeys.World, ChartKeys.Temperature), args.Year, args.Climate.TemperatureDelta);
        }

        public void RecordWeek(long week, ModelSet models)
        {
            foreach (string id in models.Countries.Select(country => country.CountryId).Where(models.War.Book.IsAtWar))
            {
                CountryWar war = models.War.Read(id);
                AddRecent((id, ChartKeys.Strength), week, war.Strength);
                AddRecent((id, ChartKeys.Supply), week, war.Supply);
            }
        }

        protected override void Rewire(ForkMap map)
        {
            _series = map.Copy(_series);
        }

        private void AddRecent((string Country, string Metric) key, long time, double value)
        {
            Line line = LineOf(key).With(time, value);
            _series[key] = line.Count > FrontWeeks ? line.Skip(1) : line;
        }

        private void RecordCountry(int year, CountrySnapshot snap, DollarDesk dollars)
        {
            IEnumerable<(string Metric, double Value)> values = ChartSample.Values(snap);
            if (snap.Finance.Output > 0.0)
            {
                values = values.Concat(ChartSample.Flows(snap, dollars));
            }

            foreach ((string metric, double value) in values)
            {
                Add((snap.CountryId, metric), year, value);
            }
        }

        private void RecordProvinces(int year, string countryId, ModelSet models)
        {
            if (models.Focus == null)
            {
                return;
            }

            foreach (string province in models.War.Map.HeldBy(countryId))
            {
                Add((countryId, ChartKeys.Province(province)), year, 1.0 - models.Focus.Life.Separatism(province));
            }
        }

        private void Add((string Country, string Metric) key, long time, double value) =>
            _series[key] = LineOf(key).With(time, value);

        private Line LineOf((string Country, string Metric) key) =>
            _series.TryGetValue(key, out Line? found) ? found : new Line((time, value) => new ChartPoint(time, value));
    }
}
