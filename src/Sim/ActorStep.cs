using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal sealed class ActorStep
    {
        private readonly ModelSet _models;
        private readonly ActorRules _rules;
        private readonly long _seed;
        private readonly Func<string, IDecisionSource> _sourceFactory;
        private readonly Dictionary<string, IDecisionSource> _sources = new Dictionary<string, IDecisionSource>();
        private readonly LeaderStep _leaders;
        private readonly Dictionary<string, Government> _governments = new Dictionary<string, Government>();
        private readonly Dictionary<string, List<ActorEvent>> _events = new Dictionary<string, List<ActorEvent>>();
        private readonly DecisionDesk _decisions;
        private readonly DiplomacyDesk _diplomacy;
        private readonly WarDesk _war;

        public ActorStep(ModelSet models, SeededRandom random, long seed, Func<string, IDecisionSource> sources)
        {
            _models = models;
            _rules = models.Content.World.Politics.Actors;
            _seed = seed;
            _sourceFactory = sources;
            _leaders = new LeaderStep(_rules.Leaders, random);
            _decisions = new DecisionDesk(models, id => _governments[id], id => _sources[id]);
            _diplomacy = new DiplomacyDesk(models, id => _governments[id], _decisions, seed);
            _war = new WarDesk(models, id => _governments[id], _decisions, seed);
            foreach (Country country in models.Countries)
            {
                Register(country);
            }
        }

        public DecisionDesk Decisions => _decisions;
        public DiplomacyDesk Diplomacy => _diplomacy;
        public DomainAutomation Automation { get; } = new DomainAutomation();

        public bool TryGovernment(string countryId, out Government? government) =>
            _governments.TryGetValue(countryId, out government);

        public void Register(Country country)
        {
            string id = country.CountryId;
            if (!_governments.ContainsKey(id))
            {
                _events[id] = new List<ActorEvent>();
                _sources[id] = _sourceFactory(id);
                _governments[id] = Found(country);
            }
        }

        public void ResetForRevival(string countryId) => _governments.GetValueOrDefault(countryId)?.Queue.Clear();

        public PolicyDesk Desk(string countryId) => _governments[countryId].Queue;

        public ActorReading Read(string countryId) =>
            new ActorReading(_governments[countryId], LeversOf(countryId), _events[countryId].ToList());

        public bool SetProvinceIntegration(string countryId, string provinceId, string policyId)
        {
            var move = new IntegrationMove(provinceId, policyId);
            return _governments.TryGetValue(countryId, out Government? government)
                && IntegrationCandidates.SetPolicy(_models, government, countryId, move);
        }

        public void Run(int year)
        {
            double meanPopulation = ForecastPlans.MeanPopulation(_models);
            for (int index = 0; index < _models.Countries.Count; index++)
            {
                Country country = _models.Countries[index];
                _events[country.CountryId] = new List<ActorEvent>();
                if (_models.IsLive(country.CountryId))
                {
                    Step(country, new StreamKey(_seed, year, index), meanPopulation);
                }
            }

            _diplomacy.Resolve(year);
            _war.Resolve(year);
        }

        private static bool IsReformist(Leader leader) =>
            leader.Traits.Any(item => item.TraitId == GovernanceKeys.ReformistTrait);

        private Government Found(Country country)
        {
            var metrics = Metrics(country);
            Leader leader = _leaders.Install(country, new TermStart(TickScheduler.StartYear, 1, metrics));
            var government = new Government(_rules.Capital, leader);
            government.Queue.IsReformist = IsReformist(leader);
            ConfigureBureaucracy(government, country.CountryId);
            return government;
        }

        private void ConfigureBureaucracy(Government gov, string id)
        {
            int step = _models.Finance.Policy(id).Steps.GetValueOrDefault(GovernanceKeys.Bureaucracy);
            gov.SetBureaucracy(_rules.Bureaucracy.CapitalRateScale(step), _rules.Bureaucracy.CapitalCapBonus(step));
        }

        private void Step(Country country, StreamKey key, double meanPopulation)
        {
            string id = country.CountryId;
            Government government = _governments[id];
            ConfigureBureaucracy(government, id);
            double upkeep = _models.Focus?.Life.Integration.Upkeep(id, _models.War.Map) ?? 0.0;
            government.Accrue(_models.Society.Read(id).Stability, upkeep + _models.Diplomacy.SovereigntyPenalty(id));
            if (key.Year >= government.Leader.TermEnd)
            {
                var start = new TermStart(key.Year, government.Leader.Number + 1, Metrics(country));
                _events[id].AddRange(_leaders.Rotate(country, government, start));
                government.Queue.IsReformist = IsReformist(government.Leader);
            }

            if (IsTurn(country, key, meanPopulation))
            {
                RunDecisions(country, key, _models.Finance.Read(id).IsInCrisis, meanPopulation);
            }
        }

        private void RunDecisions(Country country, StreamKey key, bool isInCrisis, double meanPopulation)
        {
            string id = country.CountryId;
            ForecastPlan plan = ForecastPlans.For(_models, country, key, meanPopulation);
            DecideIntegration(country, key, plan);
            Decide(country, key, isInCrisis, plan);
            if (Automation.IsAutomated(id, AdvisorDomain.Diplomacy))
            {
                _diplomacy.Decide(country, plan);
            }

            if (Automation.IsAutomated(id, AdvisorDomain.Military))
            {
                _war.Decide(country, plan);
            }
        }

        private void DecideIntegration(Country country, StreamKey key, ForecastPlan plan)
        {
            string id = country.CountryId;
            IReadOnlyList<Candidate> options = IntegrationCandidates.Build(_models, id, _governments[id].Capital);
            if (options.Count >= 2 && _decisions.Decide(country, options, plan) is Verdict verdict)
            {
                Adopt(_governments[id], verdict, new EventStamp(key.Year, id));
            }
        }

        private bool IsTurn(Country country, StreamKey key, double meanPopulation)
        {
            ForecastRules forecast = _rules.Scoring.Forecast;
            bool coarse = ForecastPlans.IsCoarse(_models, country, meanPopulation);
            int basis = coarse ? forecast.Scale.Coarse.IntervalYears : forecast.IntervalYears;
            int budget = forecast.Scale.Think.TurnBudget;
            int spread = Math.Max(basis, (_models.Countries.Count + budget - 1) / budget);
            int interval = _models.War.Book.IsAtWar(country.CountryId) ? forecast.IntervalYears : spread;
            int phase = interval > forecast.IntervalYears ? key.Index : 0;
            return (key.Year - TickScheduler.StartYear + phase) % interval == 0;
        }

        private Amounts LeversOf(string countryId) => _models.Finance.Policy(countryId).Levers();

        private Dictionary<string, double> Metrics(Country country)
        {
            var inputs = new MetricInputs(_models, country.CountryId, false);
            return OutlookReader.Metrics(country, inputs, _rules.Scoring.Forecast.Assets);
        }

        private void Decide(Country country, StreamKey key, bool isInCrisis, ForecastPlan plan)
        {
            string id = country.CountryId;
            var stance = new Stance(_models.Society.Read(id).Direction, _governments[id].Leader.DelayScale);
            var filter = new CandidateFilter(isInCrisis, plan.Partners);
            var built = CandidateBuilder.Build(_rules.Policy, _models.Finance.Policy(id).Steps, stance, filter);
            var allowed = built.Where(item => Automation.AllowsCandidate(id, item)).ToList();
            var all = CandidateScreen.Apply(allowed, plan, _rules.Scoring.Forecast.Scale.Think.MaxCandidates);
            if (_decisions.Decide(country, all, plan) is Verdict verdict)
            {
                Adopt(_governments[id], verdict, new EventStamp(key.Year, id));
            }
        }

        private void Adopt(Government government, Verdict verdict, EventStamp stamp)
        {
            Candidate chosen = verdict.Chosen;
            if (chosen.Label.Kind != CandidateKind.Keep && government.TrySpend(chosen.Cost))
            {
                government.Queue.Add(chosen.Edit, chosen.DelayMonths);
                _events[stamp.CountryId].Add(ActorEvent.Adopted(stamp, verdict));
            }
        }
    }
}
