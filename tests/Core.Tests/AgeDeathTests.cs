using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class AgeDeathTests
    {
        private const double Month = 1.0 / 12.0;

        [Test]
        public void DeathsRiseWithTheElderlyShareOnlyWhenAgesCount()
        {
            var youthful = new AgeStructure(0.4, 0.55, 0.05);
            var aged = new AgeStructure(0.12, 0.58, 0.3);
            Assert.That(aged.CrudeDeath(0.01, ByAge()), Is.GreaterThan(2.0 * youthful.CrudeDeath(0.01, ByAge())));
            Assert.That(aged.CrudeDeath(0.01, Plain()), Is.EqualTo(0.01));
        }

        [Test]
        public void TheHeadCountLosesTheSameDeathsAsTheAgeBook()
        {
            AgeRules rules = ByAge();
            Country country = Nation(new AgeStructure(0.12, 0.58, 0.3), 1000.0);
            Demography.Step(country, Population(rules, 0.0), Living(), 1.0);
            double died = new AgeStructure(0.12, 0.58, 0.3).CrudeDeath(0.01, rules);
            Assert.That(country.Ledger.Get("pop"), Is.EqualTo(1000.0 * (1.0 - died)).Within(1e-9));
        }

        [Test]
        public void SeniorsKeepAYoungCountryFromAgingTooSoon()
        {
            var smooth = new AgeStructure(0.4, 0.55, 0.05);
            var staged = new AgeStructure(0.4, 0.55, 0.05);
            AgeRules withSeniors = ByAge().WithDeathsByAge(0.4, new SeniorRules(25.0, 0.56, -0.83));
            for (int year = 0; year < 10; year++)
            {
                smooth.Step(0.03, 0.01, 1.0, ByAge());
                staged.Step(0.03, 0.01, 1.0, withSeniors);
            }

            Assert.That(staged.Elderly, Is.LessThan(smooth.Elderly));
            Assert.That(staged.Senior, Is.GreaterThan(0.0).And.LessThan(staged.Working));
            Assert.That(staged.Clone().Senior, Is.EqualTo(staged.Senior));
        }

        [TestCase(0.35)]
        [TestCase(1.0)]
        public void FiveCenturiesNeitherEmptyNorFloodACountry(double floor)
        {
            AgeRules rules = ByAge()
                .WithDeathsByAge(0.4, new SeniorRules(25.0, 0.56, -0.83))
                .WithHomes(new HomeRules(0.003, 1.0, 2.0));
            Country country = Nation(new AgeStructure(0.3, 0.63, 0.07), 1000.0);
            double births = floor < 1.0 ? 0.034 * floor : 0.014;
            for (int month = 0; month < 6000; month++)
            {
                Demography.Step(country, Population(rules, births), Living(), Month);
            }

            Assert.That(country.Ledger.Get("pop"), Is.InRange(500.0, 2000.0));
            Assert.That(country.Age.Elderly, Is.InRange(0.1, 0.25));
        }

        private static AgeRules Plain() => new AgeRules(15.0, 50.0, 6.0, new AgeStructure(0.26, 0.62, 0.12));

        private static AgeRules ByAge() => Plain().WithDeathsByAge(0.4, SeniorRules.None);

        private static LivingConditions Living() => new LivingConditions(1.0, 0.0, 0.0, 0.0);

        private static Country Nation(AgeStructure age, double people)
        {
            var ledger = new StockLedger();
            ledger.Add("pop", people);
            var country = new Country("one", ledger, new Dictionary<string, double>(), new List<Province>());
            country.SetAge(age);
            return country;
        }

        private static PopulationRules Population(AgeRules age, double births)
        {
            var flat = new DeclineCurve(1.0, 1.0);
            var transition = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var rates = new DemographyRates(births, 0.01, 0.2, transition);
            return new PopulationRules("pop", "food", rates, new List<Need>()).WithAge(age);
        }
    }
}
