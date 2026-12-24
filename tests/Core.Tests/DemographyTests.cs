using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class DemographyTests
    {
        [Test]
        public void BirthsAndDeathsScaleWithPopulation()
        {
            double small = Grow(1000, 1.0);
            double large = Grow(2000, 1.0);
            Assert.That(small, Is.EqualTo(1000 * 1.02).Within(1e-9));
            Assert.That(large, Is.EqualTo(2 * small).Within(1e-9));
        }

        [Test]
        public void StarvationRaisesDeathsButLeavesBirthsAlone()
        {
            Assert.That(Grow(1000, 0.5), Is.LessThan(1000));
            Assert.That(Grow(1000, 0.0), Is.EqualTo(1000 * (1 + 0.03 - 0.01 - 0.3)).Within(1e-9));
        }

        [Test]
        public void PopulationNeverGoesNegative()
        {
            var rates = new DemographyRates(0.0, 1.0, 1.0, Neutral());
            var rules = new PopulationRules("pop", "food", rates, new List<Need>());
            var ledger = new StockLedger();
            ledger.Add("pop", 10);
            Demography.Step(ledger, rules, new LivingConditions(0.0, 0.0, 0.0, 0.0), 1.0);
            Assert.That(ledger.Get("pop"), Is.EqualTo(0));
        }

        [Test]
        public void NeedsAreMetInFullOrByCoverage()
        {
            var ledger = new StockLedger();
            ledger.Add("food", 30);
            ledger.Add("fuel", 1000);
            var needs = new List<Need> { new Need("food", 0.1, true), new Need("fuel", 0.1, true) };
            IReadOnlyDictionary<string, double> coverage = NeedRule.Consume(ledger, 1000, needs);
            Assert.That(coverage["food"], Is.EqualTo(0.3).Within(1e-9));
            Assert.That(coverage["fuel"], Is.EqualTo(1.0));
            Assert.That(ledger.Get("food"), Is.EqualTo(0));
            Assert.That(ledger.Get("fuel"), Is.EqualTo(900));
        }

        [Test]
        public void FillForgetsTheCoverageOfTheLastCountry()
        {
            var coverage = new Dictionary<string, double> { { "fuel", 0.2 } };
            var needs = new List<Need> { new Need("food", 0.1, true) };
            var ledger = new StockLedger();
            ledger.Add("food", 50);
            NeedRule.Fill(coverage, ledger, needs, (1000.0, 0.5));
            Assert.That(coverage, Has.Count.EqualTo(1));
            Assert.That(coverage["food"], Is.EqualTo(0.25).Within(1e-9));
        }

        [Test]
        public void ZeroPopulationNeedsNothing()
        {
            var ledger = new StockLedger();
            var needs = new List<Need> { new Need("food", 0.1, true) };
            Assert.That(NeedRule.Consume(ledger, 0, needs)["food"], Is.EqualTo(1.0));
        }

        [Test]
        public void HighCostOfLivingCutsBirths()
        {
            TransitionCurve curve = Transition();
            double easy = curve.Birth(0.03, new LivingConditions(1.0, 0.1, 0.0, 0.0));
            double squeezed = curve.Birth(0.03, new LivingConditions(1.0, 0.9, 0.0, 0.0));
            Assert.That(squeezed, Is.LessThan(easy / 2.0));
        }

        [Test]
        public void SchoolingCutsBirths()
        {
            TransitionCurve curve = Transition();
            double unschooled = curve.Birth(0.03, new LivingConditions(1.0, 0.1, 0.0, 0.0));
            double schooled = curve.Birth(0.03, new LivingConditions(1.0, 0.1, 20.0, 0.0));
            Assert.That(schooled, Is.LessThan(unschooled / 2.0));
        }

        [Test]
        public void ProsperityCutsBirthsEvenWithoutSchooling()
        {
            TransitionCurve curve = Transition();
            double modest = curve.Birth(0.03, new LivingConditions(1.0, 0.1, 0.0, 0.5));
            double affluent = curve.Birth(0.03, new LivingConditions(1.0, 0.1, 0.0, 6.0));
            Assert.That(affluent, Is.LessThan(modest / 2.0));
        }

        [Test]
        public void BirthsNeverFallBelowTheFloorShare()
        {
            TransitionCurve curve = Transition();
            double birth = curve.Birth(0.03, new LivingConditions(1.0, 5.0, 1000.0, 1000.0));
            Assert.That(birth, Is.EqualTo(0.03 * 0.2).Within(1e-4));
        }

        [Test]
        public void ComfortableEducatedSocietyDeclinesWhilePoorOneGrows()
        {
            var rates = new DemographyRates(0.03, 0.012, 0.0, Transition());
            var rules = new PopulationRules("pop", "food", rates, new List<Need>());
            double poor = Step(rules, new LivingConditions(1.0, 0.4, 0.5, 0.0));
            double rich = Step(rules, new LivingConditions(1.0, 0.05, 30.0, 0.0));
            Assert.That(poor, Is.GreaterThan(1000));
            Assert.That(rich, Is.LessThan(1000));
        }

        private static DeclineCurve Prosperity()
        {
            return new DeclineCurve(2.0, 2.0);
        }

        private static DeclineCurve Flat()
        {
            return new DeclineCurve(1.0, 1.0);
        }

        private static TransitionCurve Neutral()
        {
            return new TransitionCurve(new TransitionCurves(Flat(), Flat(), Flat()), 1.0, "edu");
        }

        private static TransitionCurve Transition()
        {
            var curves = new TransitionCurves(new DeclineCurve(0.5, 4.0), new DeclineCurve(5.0, 1.0), Prosperity());
            return new TransitionCurve(curves, 0.2, "edu");
        }

        private static double Step(PopulationRules rules, LivingConditions conditions)
        {
            var ledger = new StockLedger();
            ledger.Add("pop", 1000);
            Demography.Step(ledger, rules, conditions, 1.0);
            return ledger.Get("pop");
        }

        private static double Grow(double population, double coverage)
        {
            var rates = new DemographyRates(0.03, 0.01, 0.3, Neutral());
            var rules = new PopulationRules("pop", "food", rates, new List<Need>());
            var ledger = new StockLedger();
            ledger.Add("pop", population);
            Demography.Step(ledger, rules, new LivingConditions(coverage, 0.0, 0.0, 0.0), 1.0);
            return ledger.Get("pop");
        }
    }
}
