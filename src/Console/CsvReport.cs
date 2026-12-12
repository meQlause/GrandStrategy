using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Sim;
using GS.Society;

namespace GS.Console
{
    public sealed class CsvReport
    {
        private readonly List<string> _stockIds;
        private readonly List<string> _perCapitaIds;
        private readonly List<string> _groupIds;
        private readonly FinanceColumns _finance;
        private readonly ActorColumns _actors;
        private readonly TradeColumns _trade;
        private readonly MigrationColumns _migration;
        private readonly List<string> _lines = new List<string>();

        public CsvReport(Simulation simulation)
        {
            Simulation run = simulation ?? throw new ArgumentNullException(nameof(simulation));
            _trade = new TradeColumns(run.TradeRules.Tradable, run.Countries.Select(country => country.CountryId));
            _migration = new MigrationColumns(run.Countries.Select(country => country.CountryId));
            _stockIds = run.Stocks.Select(stock => stock.StockId).ToList();
            _perCapitaIds = run.Population.Needs.Select(need => need.StockId).ToList();
            _groupIds = run.SocietyRules.Groups.Select(group => group.GroupId).ToList();
            IEnumerable<string> categoryIds = run
                .FinanceRules.Spending.Categories.Select(item => item.CategoryId)
                .ToList();
            _finance = new FinanceColumns(categoryIds);
            _actors = new ActorColumns(categoryIds, run.LeverRanges);
            _lines.Add(Header());
        }

        public IReadOnlyList<string> Lines => _lines;

        public void Add(YearSnapshotEventArgs snapshot)
        {
            YearSnapshotEventArgs checkedSnapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            foreach (CountrySnapshot country in checkedSnapshot.Countries)
            {
                _lines.Add(Row(checkedSnapshot.Year, country, checkedSnapshot.Climate));
            }
        }

        private static string Format(double value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }

        private static void AppendDiplomacy(List<string> cells, DiplomacySnapshot diplomacy)
        {
            cells.Add(diplomacy.AllianceCount.ToString(CultureInfo.InvariantCulture));
            cells.Add(diplomacy.TradePactCount.ToString(CultureInfo.InvariantCulture));
            cells.Add(diplomacy.OrganizationCount.ToString(CultureInfo.InvariantCulture));
            cells.Add(diplomacy.PendingOfferCount.ToString(CultureInfo.InvariantCulture));
        }

        private string Header()
        {
            string[] parts =
            {
                "year,country",
                string.Join(",", _stockIds),
                "unemployment",
                string.Join(",", _perCapitaIds.Select(id => id + "_per_capita")),
                string.Join(",", _groupIds.Select(id => "sat_" + id)),
                "stabilitas,arah_negara,ekstrem,ekstrem_tahun,emigrants",
                string.Join(",", _perCapitaIds.Select(id => "coverage_" + id)),
                _finance.Header(),
                _actors.Header(),
                _trade.Header(),
                _migration.Header(),
                WarColumns.Header,
                EventColumns.Header,
                ProvinceColumns.Header,
                "tekanan_blokade",
                RankingColumns.Header,
                ClimateColumns.Header,
                AiColumns.Header,
                "alliances,trade_pacts,organizations,pending_offers",
                IdentityColumns.Header,
                GovernanceColumns.Header,
                DepthColumns.Header,
            };
            return string.Join(",", parts);
        }

        private string Row(int year, CountrySnapshot country, ClimateReading climate)
        {
            SocietyReading society = country.Society;
            var cells = new List<string> { year.ToString(CultureInfo.InvariantCulture), country.CountryId };
            cells.AddRange(_stockIds.Select(id => Format(country.Stocks[id])));
            cells.Add(Format(society.Unemployment));
            cells.AddRange(_perCapitaIds.Select(id => Format(country.PerCapita[id])));
            cells.AddRange(_groupIds.Select(id => Format(society.Satisfaction[id])));
            cells.Add(Format(society.Stability));
            cells.Add(Format(society.Direction));
            cells.Add(society.IsExtreme ? "1" : "0");
            cells.Add(society.ExtremeYears.ToString(CultureInfo.InvariantCulture));
            cells.Add(Format(society.Emigrants));
            cells.AddRange(_perCapitaIds.Select(id => Format(society.Levels[id])));
            cells.AddRange(_finance.Cells(country.Finance));
            cells.AddRange(_actors.Cells(country.Actors));
            cells.AddRange(_trade.Cells(country));
            cells.AddRange(_migration.Cells(country.Migration));
            cells.AddRange(WarColumns.Cells(country.War));
            cells.AddRange(EventColumns.Cells(country));
            cells.AddRange(ProvinceColumns.Cells(country.Province));
            cells.Add(Format(country.War.Blockade));
            cells.AddRange(RankingColumns.Cells(country.Ranking));
            cells.AddRange(ClimateColumns.Cells(climate));
            cells.AddRange(AiColumns.Cells(country.AiState));
            AppendDiplomacy(cells, country.Diplomacy);
            cells.AddRange(IdentityColumns.Cells(country));
            cells.AddRange(GovernanceColumns.Cells(country));
            cells.AddRange(DepthColumns.Cells(country));
            return string.Join(",", cells);
        }
    }
}
