using System;
using RatesPair = System.ValueTuple<double, double>;

namespace GS.Core
{
    public static class Demography
    {
        public static void Step(StockLedger ledger, PopulationRules rules, LivingConditions living, double yearFraction)
        {
            PopulationRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            RatesPair rates = Rates(checkedRules, living, 1.0);
            ApplyChanges(ledger, checkedRules.PopulationStockId, rates, yearFraction);
        }

        public static void Step(Country country, PopulationRules rules, LivingConditions living, double yearFraction)
        {
            Country checkedCountry = country ?? throw new ArgumentNullException(nameof(country));
            PopulationRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            double scale = checkedRules.Age.IsActive ? checkedCountry.Age.FertilityScale(checkedRules.Age) : 1.0;
            RatesPair rates = Rates(checkedRules, living, scale);
            double died = checkedCountry.Age.CrudeDeath(rates.Item2, checkedRules.Age);
            ApplyChanges(checkedCountry.Ledger, checkedRules.PopulationStockId, (rates.Item1, died), yearFraction);
            if (checkedRules.Age.IsActive)
            {
                checkedCountry.Age.Step(rates.Item1, rates.Item2, yearFraction, checkedRules.Age);
            }
        }

        private static RatesPair Rates(PopulationRules rules, LivingConditions living, double scale)
        {
            LivingConditions conditions = living ?? throw new ArgumentNullException(nameof(living));
            double fed = Math.Min(1.0, Math.Max(0.0, conditions.FoodCoverage));
            double birth = rules.Rates.Transition.Birth(rules.Rates.Birth, conditions) * scale;
            double death = rules.Rates.Death + (rules.Rates.Starvation * (1.0 - fed));
            return (birth, death);
        }

        private static void ApplyChanges(StockLedger ledger, string stockId, RatesPair rates, double years)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            double population = stocks.Get(stockId);
            stocks.Remove(stockId, population * rates.Item2 * years);
            stocks.Add(stockId, population * rates.Item1 * years);
        }
    }
}
