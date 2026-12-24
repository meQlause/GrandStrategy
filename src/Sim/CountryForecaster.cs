using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GS.Actors;
using GS.Core;
using GS.Economy;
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
            Parallel.For(0, candidates.Count, _models.Threads, index => outlooks[index] = Project(candidates[index]));
            return outlooks;
        }

        public IReadOnlyList<Outlook> ForecastMonthly(IReadOnlyList<Candidate> candidates)
        {
            var outlooks = new Outlook[candidates.Count];
            void Forecast(int index) => outlooks[index] = Months(Open(candidates[index]));
            Parallel.For(0, candidates.Count, _models.Threads, Forecast);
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
            ghost.SetOrders(finance.Flow(id));
            return ghost;
        }

        private static List<string> Ordered(ModelSet models, ISet<string> ids)
        {
            return models.Countries.Select(item => item.CountryId).Where(ids.Contains).ToList();
        }

        private static Dictionary<string, Country> SelfOnly(Country self) =>
            new Dictionary<string, Country>(1) { { self.CountryId, self } };

        private ForecastSession Open(Candidate candidate)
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
            return new ForecastSession(run, new MarketStep(models, _ghosts), country, models);
        }

        private Outlook Project(Candidate candidate)
        {
            ForecastSession session = Open(candidate);
            var years = new List<Outlook>(_plan.HorizonYears);
            for (int year = 0; year < _plan.HorizonYears; year++)
            {
                years.Add(Year(session));
            }

            return OutlookReader.Average(years);
        }

        private Outlook Months(ForecastSession session)
        {
            session.Models.Finance.RestartBooks(session.Country.CountryId);
            Outlook last = session.Read(true);
            foreach (TickInfo info in _schedule)
            {
                bool isMonth = info.Fires(TickTier.Monthly);
                if (isMonth)
                {
                    session.SettleMonth();
                }

                session.Advance(info);
                if (isMonth)
                {
                    session.Models.Society.Refresh(session.Country, TickScheduler.MonthOfYear(info.Week));
                    last = session.Read(true);
                }
            }

            return last;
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

        private Outlook Year(ForecastSession session)
        {
            foreach (TickInfo info in _schedule)
            {
                if (info.Fires(TickTier.Monthly))
                {
                    session.SettleMonth();
                }

                session.Advance(info);
            }

            Country country = session.Country;
            ModelSet models = session.Models;
            session.Run.CloseYear();
            models.Focus?.AdvanceLife(session.Single);
            models.War.CloseYear();
            models.Climate.ForecastYear(country, models);
            Migrate(country, models);
            session.Market.Trim(country);
            return session.Read(false);
        }
    }
}
