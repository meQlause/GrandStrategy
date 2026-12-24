using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using Offers = System.Collections.Generic.IReadOnlyList<GS.Core.PactOffer>;
using Profile = GS.Sim.ProvinceProfileReading;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public IReadOnlyList<StockDefinition> Stocks => _content.Stocks;
        public PopulationRules Population => _content.World.Population;
        public double ProvinceChronicleShare => _content.ProvinceFocus?.Life.ChronicleShare ?? 1.0;
        public SocietyRules SocietyRules => _content.World.Politics.Society.Rules;
        public FinanceRules FinanceRules => _models.Finance.Rules;
        public TradeRules TradeRules => _content.World.Economy.Trade;
        public RelationBook Relations => _models.Trade.Relations;
        public HistoryRules HistoryRules => _scoring.Forecast.Scale.History;
        public Ranges LeverRanges => _player.LeverRanges();
        public IReadOnlyList<Country> Countries => _models.Countries;
        public IReadOnlyList<DominanceEra> DominanceEras => _rankings.Eras();
        public IReadOnlyList<LegacyScore> LegacyScores => _rankings.Legacy();
        public IReadOnlyDictionary<string, PowerRanking> LatestRankings => _rankings.Latest;
        public ClimateReading Climate => _models.Climate.Read();
        public ClimateRules ClimateRules => _content.Climate;
        public AiRules AiRules => _content.AiRules;
        public PlayerDesk Player => _player;
        public DollarDesk Dollars => _player.Hud.Dollars;
        public long Seed { get; }
        public long CurrentWeek => _week.Now;
        public string? PlayerCountryId => _player.PlayerCountryId;
        private ProvinceEconomy? Focus => _models.Focus;

        public CauseReport Explain(string id, string topic) => _player.Hud.Explain(id, topic);

        public CountryWar ReadWarNow(string countryId) => _models.War.Read(countryId);

        public IReadOnlyList<WarEvent> PendingWarEvents() => _models.War.PeekEvents();

        public double ReadProvinceDamage(string id, string stockId) => _models.War.Damage.Read(id, stockId);

        public string? ReadProvinceFocus(string provinceId) => Focus?.Read(provinceId);

        public double ReadProvinceCapacity(string id, string recipe) => Focus?.Contribution(id, recipe) ?? 0.0;

        public string ReadProvinceIntegration(string id) => Focus?.Life.Integration.ReadPolicy(id) ?? string.Empty;

        public Profile? ReadProvinceProfile(string id) => Focus?.Life.Integration.ReadProfile(id);

        public IReadOnlyList<ProvinceLandReading> ReadProvinceLands() => _models.Land.Snapshot();

        public IEnumerable<StatSample> History(string countryId, string stockId) => _history.Read(countryId, stockId);

        public Offers PendingDiplomacyOffers(string id) => _models.Diplomacy.PendingOffers(id);

        public IReadOnlyList<ChartPoint> Chart(string countryId, string metric) => _charts.Read(countryId, metric);

        public FinanceReading FinanceNow(string countryId) => _models.Finance.ReadNow(countryId);

        public IReadOnlyList<OccupationReading> ReadOccupations() => _models.War.Occupations();

        public IReadOnlyList<string> ProvincesOf(string countryId) => _models.War.Map.HeldBy(countryId).ToList();

        public IReadOnlyList<string> NeighborsOf(string countryId)
        {
            TerritoryMap map = _models.War.Map;
            return map.HeldBy(countryId)
                .SelectMany(province => map.Province(province).NeighbourIds)
                .Select(map.Controller)
                .Where(other => other != countryId)
                .Distinct()
                .OrderBy(other => other, System.StringComparer.Ordinal)
                .ToList();
        }
    }
}
