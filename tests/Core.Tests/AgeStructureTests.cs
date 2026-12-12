using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class AgeStructureTests
    {
        [Test]
        public void NormalizationAlwaysSumsToOne()
        {
            var skewed = new AgeStructure(2.0, 5.0, 3.0);
            Assert.That(skewed.Young + skewed.Working + skewed.Elderly, Is.EqualTo(1.0).Within(1e-12));
            Assert.That(skewed.Young, Is.EqualTo(0.2).Within(1e-12));
            var negative = new AgeStructure(-1.0, -2.0, 0.0);
            Assert.That(negative.Young + negative.Working + negative.Elderly, Is.EqualTo(1.0).Within(1e-12));
            Assert.That(negative.Working, Is.EqualTo(0.6).Within(1e-12));
        }

        [Test]
        public void LowBirthRateCausesLongTermAging()
        {
            AgeRules rules = ActiveRules();
            var lowBirth = new AgeStructure(0.25, 0.6, 0.15);
            var highBirth = new AgeStructure(0.25, 0.6, 0.15);
            for (int year = 0; year < 50; year++)
            {
                lowBirth.Step(0.007, 0.01, 1.0, rules);
                highBirth.Step(0.032, 0.01, 1.0, rules);
            }

            Assert.That(lowBirth.Elderly, Is.GreaterThan(highBirth.Elderly));
            Assert.That(lowBirth.Elderly, Is.GreaterThan(0.2));
            Assert.That(lowBirth.Young, Is.LessThan(highBirth.Young));
            Assert.That(lowBirth.Young + lowBirth.Working + lowBirth.Elderly, Is.EqualTo(1.0).Within(1e-12));
        }

        [Test]
        public void LaborAndFertilityScaleRespondToWorkingShare()
        {
            AgeRules rules = ActiveRules();
            var aged = new AgeStructure(0.15, 0.45, 0.4);
            var reference = new AgeStructure(0.23, 0.62, 0.15);
            Assert.That(reference.LaborScale(rules), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(reference.FertilityScale(rules), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(aged.LaborScale(rules), Is.LessThan(0.8));
            Assert.That(aged.FertilityScale(rules), Is.LessThan(0.8));
            Assert.That(aged.FertilityScale(rules), Is.GreaterThanOrEqualTo(rules.MinFertilityScale));
            Assert.That(aged.LaborScale(AgeRules.None), Is.EqualTo(1.0));
        }

        [Test]
        public void AgingCostFactorRisesWithElderlyAndSocialSpending()
        {
            AgeRules rules = ActiveRules();
            var youngCountry = new AgeStructure(0.34, 0.58, 0.08);
            var agedCountry = new AgeStructure(0.16, 0.54, 0.3);
            double youngCost = youngCountry.AgingCostFactor(rules, 0.05, 0.05);
            double agedLowCost = agedCountry.AgingCostFactor(rules, 0.0, 0.0);
            double agedHighCost = agedCountry.AgingCostFactor(rules, 0.5, 0.5);
            Assert.That(agedLowCost, Is.GreaterThan(youngCost));
            Assert.That(agedHighCost, Is.GreaterThan(agedLowCost));
            Assert.That(agedCountry.AgingCostFactor(AgeRules.None, 0.5, 0.5), Is.EqualTo(0.0));
        }

        [Test]
        public void DemographyStepAdvancesAgeAndCloneIsolatesCountry()
        {
            AgeRules rules = ActiveRules();
            PopulationRules pop = Population(rules);
            var ledger = new StockLedger();
            ledger.Add("pop", 1000.0);
            var country = new Country("one", ledger, new Dictionary<string, double>(), new List<Province>());
            country.SetAge(rules.DefaultShares);
            Country copy = country.Clone();
            var living = new LivingConditions(1.0, 0.1, 0.0, 0.0);
            for (int month = 0; month < 120; month++)
            {
                Demography.Step(copy, pop, living, 1.0 / 12.0);
            }

            Assert.That(country.Age.Elderly, Is.EqualTo(rules.DefaultShares.Elderly).Within(1e-12));
            Assert.That(copy.Age.Elderly, Is.Not.EqualTo(country.Age.Elderly));
        }

        private static AgeRules ActiveRules()
        {
            var defaults = new AgeStructure(0.23, 0.62, 0.15);
            return new AgeRules(15.0, 50.0, 3.5, defaults).WithLabor(0.62, 1.0, 0.3).WithBurden(0.2, 0.15);
        }

        private static PopulationRules Population(AgeRules age)
        {
            var flat = new DeclineCurve(1.0, 1.0);
            var transition = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var rates = new DemographyRates(0.012, 0.012, 0.2, transition);
            return new PopulationRules("pop", "food", rates, new List<Need>()).WithAge(age);
        }
    }
}
