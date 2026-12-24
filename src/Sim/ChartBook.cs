using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Series = System.Collections.Generic.IReadOnlyList<GS.Sim.ChartPoint>;

namespace GS.Sim
{
    internal sealed class ChartBook
    {
        private const int FrontWeeks = 26;

        private readonly Dictionary<(string Country, string Metric), List<ChartPoint>> _series =
            new Dictionary<(string, string), List<ChartPoint>>();

        public Series Read(string countryId, string metric) =>
            _series.TryGetValue((countryId, metric), out List<ChartPoint>? found) ? found : Array.Empty<ChartPoint>();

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
                Trim(Add((id, ChartKeys.Strength), week, war.Strength));
                Trim(Add((id, ChartKeys.Supply), week, war.Supply));
            }
        }

        private static void Trim(List<ChartPoint> points)
        {
            if (points.Count > FrontWeeks)
            {
                points.RemoveAt(0);
            }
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

        private List<ChartPoint> Add((string Country, string Metric) key, long time, double value)
        {
            if (!_series.TryGetValue(key, out List<ChartPoint>? points))
            {
                points = new List<ChartPoint>();
                _series[key] = points;
            }

            points.Add(new ChartPoint(time, value));
            return points;
        }
    }
}
