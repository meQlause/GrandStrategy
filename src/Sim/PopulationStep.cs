using System;
using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using GS.Society;

namespace GS.Sim
{
    internal sealed class PopulationStep : Forkable
    {
        private const double YearFraction = 1.0 / TickScheduler.MonthsPerYear;

        private readonly PopulationRules _rules;
        private readonly WarRules _war;
        private FinanceModel _finance;
        private SocietyModel _society;
        private Dictionary<string, double> _coverage = new Dictionary<string, double>();

        public PopulationStep(PopulationRules rules, FinanceModel finance, SocietyModel society, WarRules war)
        {
            _rules = rules;
            _finance = finance;
            _society = society;
            _war = war;
        }

        public Allocation Pool { get; private set; } = new Allocation();

        public void Apply(Country country)
        {
            HouseholdPlan plan = _finance.BeginMonth(country);
            double population = country.Ledger.Get(_rules.PopulationStockId);
            double scale = plan.Affordability;
            Dictionary<string, double> coverage = _coverage;
            NeedRule.Fill(coverage, country.Ledger, _rules.Needs, (population * scale, scale));
            double income = _finance.EndMonth(country, coverage, _society.Read(country.CountryId).Stability);
            double food = coverage[_rules.FoodStockId];
            double standard = country.Modifiers.Resolve(SocietyKeys.LivingStandard, income);
            coverage[SocietyKeys.LivingStandard] = standard;
            coverage[SocietyKeys.AfterTax] = _finance.AfterTax(country.CountryId);
            coverage[SocietyKeys.Integration] = Integration(country);
            coverage[SocietyKeys.Security] = Security(country);
            country.Coverage.Record(coverage);
            var living = new LivingConditions(food, plan.CostOfLiving, Schooling(country), standard);
            Demography.Step(country, WithModifiedDeath(country), living, YearFraction);
        }

        protected override void Rewire(ForkMap map)
        {
            _finance = map.Fork(_finance);
            _society = map.Fork(_society);
            _coverage = map.Copy(_coverage);
            Pool = map.Fork(Pool);
        }

        private double Integration(Country country)
        {
            MigrationStocks stocks = _rules.Migration.Stocks;
            double pool = country.Ledger.Get(stocks.PoolId);
            if (!_rules.Migration.IsActive)
            {
                return 1.0;
            }

            double population = country.Ledger.Get(_rules.PopulationStockId);
            double baseRate = stocks.Integration(pool, population);
            double sensitivity = _rules.Identity.Get(IdentityKeys.Integration);
            double migrationShare = population > 0.0 ? Math.Min(1.0, pool / population) : 0.0;
            double cultural = country.Identity.IsEmpty ? 0.0 : country.Identity.Diversity;
            return baseRate * (1.0 - (sensitivity * migrationShare * cultural));
        }

        private double Security(Country country)
        {
            ExhaustionRules exhaustion = _war.Terms.Exhaustion;
            double population = country.Ledger.Get(_rules.PopulationStockId);
            return _war.IsActive ? exhaustion.Security(country.Ledger.Get(exhaustion.StockId), population) : 1.0;
        }

        private double Schooling(Country country)
        {
            double population = country.Ledger.Get(_rules.PopulationStockId);
            double schooling = country.Ledger.Get(_rules.Rates.Transition.SchoolingStockId);
            return population > 0.0 ? schooling / population : 0.0;
        }

        private PopulationRules WithModifiedDeath(Country country)
        {
            DemographyRates rates = _rules.Rates;
            double death = country.Modifiers.Resolve(FinanceKeys.Mortality, rates.Death);
            if (Math.Abs(death - rates.Death) <= 1e-12)
            {
                return _rules;
            }

            var adjusted = new DemographyRates(rates.Birth, death, rates.Starvation, rates.Transition);
            var rules = new PopulationRules(_rules.PopulationStockId, _rules.FoodStockId, adjusted, _rules.Needs);
            return rules.WithMigration(_rules.Migration).WithIdentity(_rules.Identity).WithAge(_rules.Age);
        }
    }
}
