using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Economy;
using GS.Sim;
using GS.Society;

namespace GS.Console
{
    public sealed class KronikWriter
    {
        private readonly Dictionary<string, SocietyReading> _previous = new Dictionary<string, SocietyReading>();
        private readonly Dictionary<string, FinanceReading> _previousFinance = new Dictionary<string, FinanceReading>();
        private readonly Dictionary<string, CountrySnapshot> _previousCountry =
            new Dictionary<string, CountrySnapshot>();

        private readonly FinanceKronik _finance;
        private readonly TradeKronik _trade;
        private readonly MigrationKronik _migration;
        private readonly ProvinceKronik _province;
        private readonly ClimateKronik _climate;
        private readonly AiKronik _aiKronik;
        private readonly string _populationId;
        private readonly double _lowReserve;
        private readonly Chronicle _chronicle;

        public KronikWriter(Simulation simulation)
        {
            Simulation run = simulation ?? throw new ArgumentNullException(nameof(simulation));
            _finance = new FinanceKronik(run.FinanceRules.Spending.NotableDeficit);
            _trade = new TradeKronik(run.TradeRules.Prices.SpikeThreshold);
            _migration = new MigrationKronik(run.Population.Migration.Table.NotableShare);
            _province = new ProvinceKronik(run.ProvinceChronicleShare);
            _climate = new ClimateKronik(run.ClimateRules.Milestones);
            _aiKronik = new AiKronik(run.AiRules.MilestoneTiers);
            _populationId = run.Population.PopulationStockId;
            _lowReserve = run.FinanceRules.Depletion.LowThreshold;
            _chronicle = new Chronicle(run.HistoryRules.KronikDecades);
        }

        public IEnumerable<string> Lines => _chronicle.Lines;

        public void Add(YearSnapshotEventArgs snapshot)
        {
            YearSnapshotEventArgs checkedSnapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            var populations = Populations(checkedSnapshot);
            _chronicle.Add(checkedSnapshot.Year, string.Empty, WarKronik.Lines(checkedSnapshot).ToList());
            _chronicle.Add(checkedSnapshot.Year, string.Empty, DiplomacyKronik.Lines(checkedSnapshot.DiplomacyEvents));
            _chronicle.Add(checkedSnapshot.Year, string.Empty, checkedSnapshot.DominanceEvents);
            _chronicle.Add(checkedSnapshot.Year, string.Empty, checkedSnapshot.SecessionEvents);
            var climateLines = _climate.Notable(checkedSnapshot.Year, checkedSnapshot.Climate).ToList();
            _chronicle.Add(checkedSnapshot.Year, string.Empty, climateLines);
            var aiLines = _aiKronik.Notable(checkedSnapshot.Year, checkedSnapshot.Countries).ToList();
            _chronicle.Add(checkedSnapshot.Year, string.Empty, aiLines);
            foreach (CountrySnapshot country in checkedSnapshot.Countries)
            {
                var lines = CountryLines(checkedSnapshot.Year, country, populations).ToList();
                _chronicle.Add(checkedSnapshot.Year, country.CountryId, lines);
            }
        }

        private static IEnumerable<string> Notable(SocietyReading before, SocietyReading now)
        {
            if (before.Band != now.Band)
            {
                yield return "stabilitas "
                    + (now.Stability < before.Stability ? "turun" : "naik")
                    + " ke '"
                    + now.Band
                    + "' ("
                    + now.Stability.ToString("F2", CultureInfo.InvariantCulture)
                    + "); "
                    + Cause(before, now);
            }

            if (before.IsExtreme != now.IsExtreme)
            {
                yield return now.IsExtreme ? "risiko ekstrem dimulai" : "risiko ekstrem berakhir";
            }
        }

        private static string Cause(SocietyReading before, SocietyReading now)
        {
            double direction = Math.Sign(now.Stability - before.Stability);
            Contribution? cause = now.Trace.FirstOrDefault(item => item.Delta * direction > 0.0);
            if (cause == null && now.Trace.Count > 0)
            {
                cause = now.Trace[0];
            }

            if (cause == null)
            {
                return "penyebab belum tercatat";
            }

            return "penyebab utama: "
                + cause.NeedId
                + " kelompok "
                + cause.GroupId
                + " ("
                + cause.Delta.ToString("+0.000;-0.000", CultureInfo.InvariantCulture)
                + ")";
        }

        private List<string> CountryLines(int year, CountrySnapshot country, Dictionary<string, double> people)
        {
            var lines = new List<string>();
            string prefix = year.ToString(CultureInfo.InvariantCulture) + " " + country.CountryId + ": ";
            if (_previous.TryGetValue(country.CountryId, out SocietyReading? before))
            {
                lines.AddRange(Notable(before, country.Society).Select(text => prefix + text));
            }

            if (_previousFinance.TryGetValue(country.CountryId, out FinanceReading? earlier))
            {
                lines.AddRange(_finance.Notable(earlier, country.Finance).Select(text => prefix + text));
            }

            if (_previousCountry.TryGetValue(country.CountryId, out CountrySnapshot? last))
            {
                lines.AddRange(_trade.Notable(last, country).Select(text => prefix + text));
                if (_lowReserve > 0.0 && last.ResourceReserve >= _lowReserve && country.ResourceReserve < _lowReserve)
                {
                    string pct = (country.ResourceReserve * 100.0).ToString("F1", CultureInfo.InvariantCulture);
                    lines.Add(prefix + "cadangan sumber daya menipis ke " + pct + "%");
                }
            }

            lines.AddRange(_migration.Notable(country, people).Select(text => prefix + text));
            lines.AddRange(_province.Notable(country, people).Select(text => prefix + text));
            lines.AddRange(country.Actors.Events.Select(item => prefix + ActorKronik.Line(item)));
            lines.AddRange(EventKronik.Lines(country).Select(text => prefix + text));
            _previousCountry[country.CountryId] = country;
            _previous[country.CountryId] = country.Society;
            _previousFinance[country.CountryId] = country.Finance;
            return lines;
        }

        private Dictionary<string, double> Populations(YearSnapshotEventArgs snapshot)
        {
            return snapshot.Countries.ToDictionary(item => item.CountryId, item => item.Stocks[_populationId]);
        }
    }
}
