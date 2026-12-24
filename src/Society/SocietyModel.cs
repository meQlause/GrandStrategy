using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Society
{
    public sealed class SocietyModel : Forkable
    {
        private readonly SocietyRules _rules;
        private readonly string _populationId;
        private readonly StabilityTrace _trace;
        private readonly IdentityRules _identityRules;
        private Dictionary<string, SocietyState> _states;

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
            state.ShownStability = stability;
            state.ShownBand = state.Band;
            state.Satisfaction = _rules.Groups.ToDictionary(group => group.GroupId, group => stability);
            state.ShownSatisfaction = state.Satisfaction;
            var blend = new StabilityBlend(stability, stability, 0.0);
            state.Parts = SocietyView.Parts(state.Power, state.Satisfaction, blend);
            state.ShownParts = state.Parts;
        }

        public SocietyReading Read(string countryId)
        {
            return new SocietyReading(_states[countryId], false);
        }

        public SocietyReading ReadNow(string countryId)
        {
            return new SocietyReading(_states[countryId], true);
        }

        public void Refresh(Country country, int month)
        {
            Country checkedCountry = country ?? throw new ArgumentNullException(nameof(country));
            SocietyState state = _states[checkedCountry.CountryId];
            double share = (double)month / TickScheduler.MonthsPerYear;
            SocietyView.Satisfy(checkedCountry, state, _rules, checkedCountry.IdleShare(_populationId));
            var power = PowerRule.Weights(_rules.Groups, state.Profile, state.Direction);
            double target = SocietyView.Aim(checkedCountry, power, state.ShownSatisfaction, _identityRules);
            var blend = new StabilityBlend(state.Stability, target, _rules.Tuning.StabilityRate * share);
            state.ShownParts = SocietyView.Parts(power, state.ShownSatisfaction, blend);
            state.ShownStability = blend.Value;
            state.ShownBand = BandRule.Find(_rules.Reporting.Bands, state.ShownStability);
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
            Dictionary<string, double> levels = SocietyView.Levels(checkedCountry, state, state.Unemployment);
            checkedCountry.Coverage.Reset();
            var used = new Appraisal(levels, state.Expectations);
            Appraise(checkedCountry, state, levels);
            UpdateStability(checkedCountry, state, used);
            ApplyConsequences(checkedCountry, state);
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _states = forks.CopyEach(_states, forks.Fork);
        }

        private static double Fly(Country country, FlightRule flight, Dictionary<string, double> metrics)
        {
            double rate = ConsequenceBuilder.Rate(flight.Rule, metrics);
            return country.Ledger.Remove(flight.StockId, country.Ledger.Get(flight.StockId) * rate);
        }

        private SocietyState NewState(SocialProfile profile)
        {
            string band = BandRule.Find(_rules.Reporting.Bands, profile.Stability);
            var state = new SocietyState(profile, _rules.Groups, band);
            state.Corruption = Math.Clamp(profile.Direction * _rules.Corruption.InitialScale, 0.0, 1.0);
            state.Power = PowerRule.Weights(_rules.Groups, profile, state.Direction);
            var blend = new StabilityBlend(profile.Stability, profile.Stability, 0.0);
            state.Parts = SocietyView.Parts(state.Power, state.Satisfaction, blend);
            state.ShownParts = state.Parts;
            return state;
        }

        private void Appraise(Country country, SocietyState state, Dictionary<string, double> levels)
        {
            var satisfaction = new Dictionary<string, double>();
            var expectations = new Dictionary<string, Aspiration>();
            SocietyTuning tuning = _rules.Tuning;
            foreach (GroupDefinition group in _rules.Groups)
            {
                Aspiration expectation = state.Expectations[group.GroupId];
                var own = SocietyView.For(country, group, levels);
                satisfaction[group.GroupId] = SatisfactionRule.Overall(group, own, expectation, tuning);
                expectations[group.GroupId] = SatisfactionRule.Adapt(group, own, expectation, tuning);
            }

            state.Levels = levels;
            state.Satisfaction = satisfaction;
            state.Expectations = expectations;
        }

        private void UpdateStability(Country country, SocietyState state, Appraisal used)
        {
            Dictionary<string, double> power = PowerRule.Weights(_rules.Groups, state.Profile, state.Direction);
            state.Power = power;
            double target = SocietyView.Aim(country, power, state.Satisfaction, _identityRules);
            var blend = new StabilityBlend(state.Stability, target, _rules.Tuning.StabilityRate);
            state.Parts = SocietyView.Parts(power, state.Satisfaction, blend);
            state.ShownParts = state.Parts;
            state.Stability = blend.Value;
            ConsequenceRules effects = _rules.Consequences;
            int years = StabilityRule.NextExtremeYears(state.ExtremeYears, state.Stability, effects.ExtremeThreshold);
            state.ExtremeYears = years;
            state.IsExtreme = years >= effects.ExtremeYears;
            state.Band = BandRule.Find(_rules.Reporting.Bands, state.Stability);
            state.ShownStability = state.Stability;
            state.ShownBand = state.Band;
            state.ShownSatisfaction = state.Satisfaction;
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
