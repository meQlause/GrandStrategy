using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Society
{
    public sealed class SocietyModel
    {
        private readonly SocietyRules _rules;
        private readonly string _populationId;
        private readonly StabilityTrace _trace;
        private readonly Dictionary<string, SocietyState> _states;
        private readonly IdentityRules _identityRules;

        public SocietyModel(SocietySetup setup, string populationId, IdentityRules? identityRules = null)
        {
            SocietySetup checkedSetup = setup ?? throw new ArgumentNullException(nameof(setup));
            _rules = checkedSetup.Rules;
            _populationId = populationId;
            _identityRules = identityRules ?? IdentityRules.None;
            _trace = new StabilityTrace(_rules);
            _states = checkedSetup.Profiles.ToDictionary(item => item.Key, item => NewState(item.Value));
        }

        private SocietyModel(SocietyModel source, string countryId)
        {
            _rules = source._rules;
            _populationId = source._populationId;
            _identityRules = source._identityRules;
            _trace = source._trace;
            _states = new Dictionary<string, SocietyState> { { countryId, source._states[countryId].Clone() } };
        }

        public SocietyModel Fork(string countryId)
        {
            return new SocietyModel(this, countryId);
        }

        public void Register(string countryId, SocialProfile profile)
        {
            SocialProfile checkedProfile = profile ?? throw new ArgumentNullException(nameof(profile));
            if (!_states.ContainsKey(countryId))
            {
                _states[countryId] = NewState(checkedProfile);
            }
        }

        public SocialProfile ProfileOf(string countryId) => _states[countryId].Profile;

        public void ResetStability(string countryId, double stability)
        {
            SocietyState state = _states[countryId];
            state.Stability = stability;
            state.ExtremeYears = 0;
            state.IsExtreme = false;
            state.Band = BandRule.Find(_rules.Reporting.Bands, stability);
            foreach (GroupDefinition group in _rules.Groups)
            {
                state.Satisfaction[group.GroupId] = stability;
            }
        }

        public SocietyReading Read(string countryId)
        {
            return new SocietyReading(_states[countryId]);
        }

        public void Step(Country country)
        {
            Country checkedCountry = country ?? throw new ArgumentNullException(nameof(country));
            SocietyState state = _states[checkedCountry.CountryId];
            Step(checkedCountry, new SocietyContext { CivilLiberty = 1.0 - state.Direction });
        }

        public void Step(Country country, SocietyContext context)
        {
            Country checkedCountry = country ?? throw new ArgumentNullException(nameof(country));
            SocietyState state = _states[checkedCountry.CountryId];
            GovernanceRule.StepDirection(state, _rules.DirectionDrift, context);
            GovernanceRule.StepCorruption(checkedCountry, state, _rules.Corruption, context);
            state.Unemployment = checkedCountry.IdleShare(_populationId);
            Dictionary<string, double> levels = Observe(checkedCountry, state);
            var used = new Appraisal(levels, state.Expectations);
            Appraise(state, levels);
            UpdateStability(checkedCountry, state, used);
            ApplyConsequences(checkedCountry, state);
        }

        private static double Fly(Country country, FlightRule flight, Dictionary<string, double> metrics)
        {
            double rate = ConsequenceBuilder.Rate(flight.Rule, metrics);
            return country.Ledger.Remove(flight.StockId, country.Ledger.Get(flight.StockId) * rate);
        }

        private static Dictionary<string, double> Observe(Country country, SocietyState state)
        {
            double security = Math.Clamp(country.Modifiers.Resolve(AiKeys.UbiSecurityTarget, 0.0), 0.0, 1.0);
            double employment = 1.0 - (state.Unemployment * (1.0 - security));
            var levels = new Dictionary<string, double>();
            foreach (string id in state.Levels.Keys)
            {
                bool isJobs = id == SocietyKeys.Jobs;
                levels[id] = isJobs ? employment : country.Coverage.Average(id);
            }

            country.Coverage.Reset();
            return levels;
        }

        private SocietyState NewState(SocialProfile profile)
        {
            string band = BandRule.Find(_rules.Reporting.Bands, profile.Stability);
            var state = new SocietyState(profile, _rules.Groups, band);
            state.Corruption = Math.Clamp(profile.Direction * _rules.Corruption.InitialScale, 0.0, 1.0);
            state.Power = PowerRule.Weights(_rules.Groups, profile, state.Direction);
            return state;
        }

        private void Appraise(SocietyState state, Dictionary<string, double> levels)
        {
            var satisfaction = new Dictionary<string, double>();
            var expectations = new Dictionary<string, Aspiration>();
            SocietyTuning tuning = _rules.Tuning;
            foreach (GroupDefinition group in _rules.Groups)
            {
                Aspiration expectation = state.Expectations[group.GroupId];
                satisfaction[group.GroupId] = SatisfactionRule.Overall(group, levels, expectation, tuning);
                expectations[group.GroupId] = SatisfactionRule.Adapt(group, levels, expectation, tuning);
            }

            state.Levels = levels;
            state.Satisfaction = satisfaction;
            state.Expectations = expectations;
        }

        private void UpdateStability(Country country, SocietyState state, Appraisal used)
        {
            Dictionary<string, double> power = PowerRule.Weights(_rules.Groups, state.Profile, state.Direction);
            state.Power = power;
            double raw = StabilityRule.Target(power, state.Satisfaction);
            double sensitivity = _identityRules.Get(IdentityKeys.Stability);
            if (sensitivity > 0.0 && !country.Identity.IsEmpty)
            {
                raw = Math.Max(0.0, 1.0 - ((1.0 - raw) * (1.0 + (country.Identity.Diversity * sensitivity))));
            }

            double target = country.Modifiers.Resolve(SocietyKeys.Stability, raw);
            state.Stability = StabilityRule.Smooth(state.Stability, target, _rules.Tuning.StabilityRate);
            ConsequenceRules effects = _rules.Consequences;
            int years = StabilityRule.NextExtremeYears(state.ExtremeYears, state.Stability, effects.ExtremeThreshold);
            state.ExtremeYears = years;
            state.IsExtreme = years >= effects.ExtremeYears;
            state.Band = BandRule.Find(_rules.Reporting.Bands, state.Stability);
            state.Trace = _trace.Compute(power, used, state.Last);
            state.Last = used;
        }

        private void ApplyConsequences(Country country, SocietyState state)
        {
            var metrics = new Dictionary<string, double>(state.Satisfaction);
            metrics[SocietyKeys.Stability] = state.Stability;
            foreach (Modifier modifier in ConsequenceBuilder.Build(_rules.Consequences, metrics))
            {
                country.Modifiers.Put(modifier);
            }

            double rate = ConsequenceBuilder.EmigrationRate(_rules.Consequences, metrics);
            double population = country.Ledger.Get(_populationId);
            state.Emigrants = country.Ledger.Remove(_populationId, population * rate);
            var flights = _rules.Consequences.Flights;
            state.Flights = flights.ToDictionary(item => item.StockId, item => Fly(country, item, metrics));
        }
    }
}
