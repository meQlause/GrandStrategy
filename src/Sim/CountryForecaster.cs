using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GS.Actors;
using GS.Core;
using GS.Economy;
using GS.Society;
using GS.Trade;

namespace GS.Sim
{
    internal sealed class CountryForecaster : IForecaster
    {
        private readonly ModelSet _models;
        private readonly Country _country;
        private readonly PolicyDesk _desk;
        private readonly ForecastPlan _plan;
        private readonly TickInfo[] _schedule;
        private readonly List<Participant> _ghosts;
        private readonly List<MigrationNode> _seats;
        private readonly List<string> _partnerIds;
        private readonly MigrationStep _migration;

        public CountryForecaster(ModelSet models, Country country, PolicyDesk desk, ForecastPlan plan)
        {
            _models = models;
            _country = country;
            _desk = desk;
            _plan = plan;
            _models.War.Map.PrepareParallel();
            _models.Research?.PrepareParallel();
            _migration = new MigrationStep(models.Content.World.Population, models.Content.Identity);
            _partnerIds = Ordered(models, plan.Partners);
            var others = _partnerIds.Where(id => id != country.CountryId).Select(id => models.ById[id]).ToList();
            _ghosts = Ghosts(models.Finance, others);
            _seats = Seats(models, others);
            bool hasWeekly = models.Content.Recipes.Any(recipe => recipe.Tier == TickTier.Weekly);
            _schedule = Enumerable
                .Range(0, TickScheduler.WeeksPerYear)
                .Select(week => TickScheduler.Resolve(week))
                .Where(info => hasWeekly || info.Fires(TickTier.Monthly))
                .ToArray();
        }

        public IReadOnlyList<Outlook> Forecast(IReadOnlyList<Candidate> candidates)
        {
            var outlooks = new Outlook[candidates.Count];
            Parallel.For(0, candidates.Count, index => outlooks[index] = Project(candidates[index]));
            return outlooks;
        }

        private static List<Participant> Ghosts(FinanceModel finance, IReadOnlyList<Country> others)
        {
            return others.Select(other => Ghost(finance, other)).ToList();
        }

        private static List<MigrationNode> Seats(ModelSet models, IReadOnlyList<Country> others)
        {
            return others.Select(other => MigrationNodes.For(other, other.Ledger.Clone(), models)).ToList();
        }

        private static Participant Ghost(FinanceModel finance, Country other)
        {
            string id = other.CountryId;
            var ghost = new Participant(id, other.Ledger.Clone(), finance.Policy(id).Trade, finance.Level(id));
            ghost.SetIdentity(other.Identity);
            return ghost;
        }

        private static List<string> Ordered(ModelSet models, ISet<string> ids)
        {
            return models.Countries.Select(item => item.CountryId).Where(ids.Contains).ToList();
        }

        private static Outlook ReadOutlook(Country country, ModelSet models)
        {
            string id = country.CountryId;
            SocietyReading society = models.Society.Read(id);
            IReadOnlyList<AssetValue> assets = models.Content.World.Politics.Actors.Scoring.Forecast.Assets;
            var inputs = new MetricInputs(models, id);
            var metrics = OutlookReader.Metrics(country, inputs, assets);
            return new Outlook(society.Satisfaction, metrics, metrics);
        }

        private static void StepResearch(Country[] single, ModelSet models)
        {
            if (models.Research != null)
            {
                models.Research.Month(single, models.Finance, models.Content.AiRules);
                if (models.War.Book.Fronts.Count > 0)
                {
                    models.War.SetTech(models.Research.Powers());
                }
            }
        }

        private static Dictionary<string, Country> SelfOnly(Country self) =>
            new Dictionary<string, Country>(1) { { self.CountryId, self } };

        private Outlook Project(Candidate candidate)
        {
            string id = _country.CountryId;
            bool hasWar = candidate.Edit.War != null || _models.War.Book.IsAtWar(id);
            HashSet<string>? parties = hasWar ? WarParties.For(_models, id, candidate.Edit) : null;
            ModelSet models = _models.Fork(id, parties == null ? _partnerIds : Active(parties));
            PolicyDesk desk = _desk.Clone();
            desk.Add(candidate.Edit, candidate.DelayMonths);
            StreamKey key = _plan.Key;
            SeededRandom stream = SeededRandom.Split(key.Seed, key.Year, key.Index);
            var weather = new HarvestWeather(models.Content.World.Weather, stream);
            Country country = _country.Clone();
            string people = models.Content.World.Population.PopulationStockId;
            models.War.Bind(parties == null ? SelfOnly(country) : Rivals(country, parties), people);
            var run = new CountryRun(country, models, desk, weather);
            var market = new MarketStep(models, _ghosts);
            var single = new[] { country };
            var years = new List<Outlook>(_plan.HorizonYears);
            for (int year = 0; year < _plan.HorizonYears; year++)
            {
                years.Add(Year(run, market, single, models));
            }

            return OutlookReader.Average(years);
        }

        private List<string> Active(HashSet<string> parties)
        {
            return parties.IsSubsetOf(_plan.Partners)
                ? _partnerIds
                : Ordered(_models, new HashSet<string>(_plan.Partners.Concat(parties)));
        }

        private Dictionary<string, Country> Rivals(Country self, IEnumerable<string> parties)
        {
            var countries = new Dictionary<string, Country> { { self.CountryId, self } };
            foreach (string partyId in parties.Where(partyId => partyId != self.CountryId))
            {
                countries[partyId] = _models.ById[partyId].Clone();
            }

            return countries;
        }

        private void Migrate(Country country, ModelSet models)
        {
            var nodes = new List<MigrationNode> { MigrationNodes.For(country, country.Ledger, models) };
            nodes.AddRange(_seats.Select(seat => seat.Fresh()));
            _migration.Run(nodes, models.Trade);
            country.UpdateIdentity(nodes[0].Identity);
        }

        private Outlook Year(CountryRun run, MarketStep market, Country[] single, ModelSet models)
        {
            Country country = single[0];
            foreach (TickInfo info in _schedule)
            {
                if (info.Fires(TickTier.Monthly))
                {
                    market.Settle(single);
                    models.Depletion.AdvanceMonth(single);
                    models.Focus?.AdvanceMonth(single);
                }

                run.Advance(info);
                if (info.Fires(TickTier.Monthly))
                {
                    StepResearch(single, models);
                    double weeks = (double)TickScheduler.WeeksPerYear / TickScheduler.MonthsPerYear;
                    models.War.Tick(info, weeks);
                }
            }

            run.CloseYear();
            models.Focus?.AdvanceLife(single);
            models.War.CloseYear();
            models.Climate.ForecastYear(country, models);
            Migrate(country, models);
            market.Trim(country);
            return ReadOutlook(country, models);
        }
    }
}
