using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Society;
using Countries = System.Collections.Generic.IReadOnlyList<GS.Core.Country>;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal static class SnapshotBuilder
    {
        public static YearSnapshotEventArgs Build(int year, ContentSet content, Readers readers, Countries live)
        {
            var countries = new List<CountrySnapshot>();
            var levers = content.World.Politics.Actors.Policy.Levers;
            Ranges ranges = levers.ToDictionary(item => item.Target, item => item.Range);
            foreach (Country country in live)
            {
                countries.Add(BuildEntry(country, content, readers, ranges));
            }

            return new YearSnapshotEventArgs(year, countries, readers.War.DrainEvents())
            {
                DiplomacyEvents = readers.DiplomacyEvents,
                DominanceEvents = readers.DominanceEvents,
                SecessionEvents = readers.SecessionEvents,
                Climate = readers.Climate,
            };
        }

        private static CountrySnapshot BuildEntry(Country country, ContentSet content, Readers readers, Ranges ranges)
        {
            PopulationRules rules = content.World.Population;
            Dictionary<string, double> stocks = Levels(country, content.Stocks.Select(stock => stock.StockId));
            Dictionary<string, double> perCapita = PerCapita(country, rules);
            SocietyReading society = readers.Society.Read(country.CountryId);
            FinanceReading finance = readers.Finance.Read(country.CountryId);
            var actors = readers.Actors.Read(country.CountryId);
            var polity = new PolityReading(society, finance, actors, readers.Migration.Read(country.CountryId));
            var trade = readers.Market.Read(country);
            var snapshot = new CountrySnapshot(country.CountryId, new StockReport(stocks, perCapita), polity, trade);
            snapshot.War = readers.War.Read(country.CountryId);
            snapshot.War.Blockade = readers.War.Blockade(country.CountryId, readers.Focus);
            snapshot.GameEvents = readers.Events.Where(item => item.CountryId == country.CountryId).ToList();
            snapshot.Province = readers.Focus?.Life.Reading(country.CountryId) ?? new ProvinceLifeReading();
            snapshot.Ranking = readers.Rankings.GetValueOrDefault(country.CountryId) ?? PowerRanking.Empty;
            snapshot.AiState = ReadAi(country, content.AiRules, readers, ranges);
            snapshot.Diplomacy = ReadDiplomacy(country.CountryId, readers);
            snapshot.Diversity = country.Identity.Diversity;
            snapshot.ElderlyShare = country.Age.Elderly;
            snapshot.Inflation = finance.Inflation;
            snapshot.Corruption = society.Corruption;
            snapshot.ResourceReserve = readers.Depletion.ReadRatio(country.CountryId);
            snapshot.ResearcherBrainDrain = readers.Research?.BrainDrain(country.CountryId) ?? 0.0;
            snapshot.Capacities = country.Capacities;
            snapshot.TechTiers = readers.Research?.Tiers(country.CountryId) ?? snapshot.TechTiers;
            snapshot.Techs = readers.Research?.Techs(country.CountryId) ?? snapshot.Techs;
            return snapshot;
        }

        private static DiplomacySnapshot ReadDiplomacy(string countryId, Readers readers)
        {
            DiplomacySnapshot baseSnapshot = readers.Diplomacy.Read(countryId);
            var events = readers
                .DiplomacyEvents.Where(item => item.ActorId == countryId || item.TargetId == countryId)
                .ToList();
            return new DiplomacySnapshot
            {
                AllianceCount = baseSnapshot.AllianceCount,
                TradePactCount = baseSnapshot.TradePactCount,
                OrganizationCount = baseSnapshot.OrganizationCount,
                PendingOfferCount = baseSnapshot.PendingOfferCount,
                Allies = baseSnapshot.Allies,
                TradePartners = baseSnapshot.TradePartners,
                OrganizationNames = baseSnapshot.OrganizationNames,
                Events = events,
            };
        }

        private static AiReading ReadAi(Country country, AiRules aiRules, Readers readers, Ranges ranges)
        {
            if (!aiRules.IsActive)
            {
                return AiReading.Empty;
            }

            string id = country.CountryId;
            int tier = readers.Research?.Tier(id, aiRules.Stocks.BranchId) ?? 0;
            double compute = country.Ledger.Get(aiRules.Stocks.ComputeStock);
            double workers = country.Ledger.Get(aiRules.Stocks.WorkerStock);
            double automation = aiRules.LaborCut(tier, compute, workers);
            Steps steps = readers.Finance.Policy(id).Steps;
            string program = StepName(steps, ranges, AiKeys.ProgramLever);
            string ubi = StepName(steps, ranges, AiKeys.UbiLever);
            return new AiReading(tier, automation, program, ubi);
        }

        private static string StepName(Steps steps, Ranges ranges, string target)
        {
            if (!ranges.TryGetValue(target, out LeverRange? range))
            {
                return string.Empty;
            }

            int step = steps.GetValueOrDefault(target);
            return range.Names[Math.Clamp(step, 0, range.Names.Count - 1)];
        }

        private static Dictionary<string, double> Levels(Country country, IEnumerable<string> stockIds)
        {
            return stockIds.ToDictionary(id => id, id => country.Ledger.Get(id));
        }

        private static Dictionary<string, double> PerCapita(Country country, PopulationRules rules)
        {
            double population = country.Ledger.Get(rules.PopulationStockId);
            IEnumerable<string> ids = rules.Needs.Select(need => need.StockId);
            return ids.ToDictionary(id => id, id => population > 0.0 ? country.Ledger.Get(id) / population : 0.0);
        }
    }
}
