using System;
using System.Collections.Generic;
using GS.Economy;
using GS.Research;
using GS.Society;
using GS.Trade;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    public sealed class CountrySnapshot
    {
        public CountrySnapshot(string id, StockReport stocks, PolityReading polity, TradeReading trade)
        {
            CountryId = id;
            StockReport checkedStocks = stocks ?? throw new ArgumentNullException(nameof(stocks));
            Stocks = checkedStocks.Levels;
            PerCapita = checkedStocks.PerCapita;
            Polity = polity ?? throw new ArgumentNullException(nameof(polity));
            Trade = trade ?? throw new ArgumentNullException(nameof(trade));
        }

        public string CountryId { get; }

        public CountryWar War { get; internal set; } = null!;

        public IReadOnlyList<EventRecord> GameEvents { get; internal set; } = new List<EventRecord>();

        public ProvinceLifeReading Province { get; internal set; } = new ProvinceLifeReading();

        public PowerRanking Ranking { get; internal set; } = PowerRanking.Empty;

        public AiReading AiState { get; internal set; } = AiReading.Empty;

        public DiplomacySnapshot Diplomacy { get; internal set; } = DiplomacySnapshot.Empty;

        public double Diversity { get; internal set; }

        public double ElderlyShare { get; internal set; }

        public double Inflation { get; internal set; }

        public double Corruption { get; internal set; }

        public double ResourceReserve { get; internal set; } = 1.0;

        public double ResearcherBrainDrain { get; internal set; }

        public Amounts Capacities { get; internal set; } = new Dictionary<string, double>();

        public IReadOnlyDictionary<string, int> TechTiers { get; internal set; } = new Dictionary<string, int>();

        public TechSet Techs { get; internal set; } = TechSet.Empty;

        public Amounts Stocks { get; }

        public Amounts PerCapita { get; }

        public PolityReading Polity { get; }

        public TradeReading Trade { get; }

        public SocietyReading Society => Polity.Society;

        public FinanceReading Finance => Polity.Finance;

        public ActorReading Actors => Polity.Actors;

        public MigrationReading Migration => Polity.Migration;
    }
}
