using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class BureaucracyFinanceTests
    {
        private static readonly Dictionary<string, double> NoBudget = new Dictionary<string, double>();
        private static readonly string[] PairNames = { "a", "b" };
        private static readonly double[] StepValues = { 0.0, 0.5, 1.0 };
        private static readonly string[] StepNames = { "a", "b", "c" };

        [Test]
        public void MaintenanceCostRisesProgressivelyAndAddsToDeficit()
        {
            BureaucracyRules rules = Rules();
            double[] deficits = Enumerable.Range(0, 3).Select(step => DeficitAt(rules, step)).ToArray();
            double firstJump = deficits[1] - deficits[0];
            double secondJump = deficits[2] - deficits[1];
            Assert.That(deficits[0], Is.GreaterThan(0.0));
            Assert.That(secondJump, Is.GreaterThan(firstJump));
        }

        [Test]
        public void TaxEfficiencyReducesInformalLeakageWithDiminishingReturns()
        {
            BureaucracyRules rules = Rules();
            double[] revenues = Enumerable.Range(0, 3).Select(step => RevenueAt(rules, step, 0.6)).ToArray();
            double firstGain = revenues[1] - revenues[0];
            double secondGain = revenues[2] - revenues[1];
            Assert.That(firstGain, Is.GreaterThan(0.0));
            Assert.That(secondGain, Is.GreaterThan(0.0));
            Assert.That(secondGain, Is.LessThan(firstGain));
        }

        private static double DeficitAt(BureaucracyRules bureaucracy, int step)
        {
            FinanceModel model = ModelWith(bureaucracy, step, 0.0, 0.0);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            return model.Read("one").Deficit;
        }

        private static double RevenueAt(BureaucracyRules bureaucracy, int step, double informal)
        {
            FinanceModel model = ModelWith(bureaucracy, step, 0.2, informal);
            Country country = FinanceFixture.Country();
            FinanceFixture.Month(model, country);
            model.CloseYear(country);
            return model.Read("one").Revenue;
        }

        private static FinanceModel ModelWith(BureaucracyRules bureaucracy, int step, double tax, double informal)
        {
            FinanceModel baseModel = FinanceFixture.Model(new TaxRates(tax, 0.0, NoBudget, informal), NoBudget, 0.0);
            FinanceRules rules = baseModel.Rules.WithBureaucracy(bureaucracy);
            FiscalPolicy basePolicy = baseModel.Policy("one");
            var ranges = new Dictionary<string, LeverRange>(basePolicy.Levers().Count + 1);
            foreach (KeyValuePair<string, double> item in basePolicy.Levers())
            {
                ranges[item.Key] = new LeverRange(new[] { item.Value, item.Value + 1.0 }, PairNames);
            }

            ranges[GovernanceKeys.Bureaucracy] = new LeverRange(StepValues, StepNames);
            var steps = new Dictionary<string, int>(basePolicy.Steps) { { GovernanceKeys.Bureaucracy, step } };
            var policy = new FiscalPolicy(new PolicyLevels(ranges, steps), NoBudget, informal, 0.0);
            var policies = new Dictionary<string, FiscalPolicy> { { "one", policy } };
            var setup = new FinanceSetup(rules, policies);
            return new FinanceModel(setup, new List<Recipe> { FinanceFixture.Farm }, Population());
        }

        private static PopulationRules Population()
        {
            var flat = new DeclineCurve(1.0, 1.0);
            var curve = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var needs = new List<Need> { new Need("pangan", 0.1, true) };
            return new PopulationRules("pekerja", "pangan", new DemographyRates(0, 0, 0, curve), needs);
        }

        private static BureaucracyRules Rules()
        {
            var levels = new List<BureaucracyLevel>
            {
                new BureaucracyLevel(0.01, 0.01, 0.0).WithCapital(0.0, 0.0),
                new BureaucracyLevel(0.03, 0.03, 0.2).WithCapital(0.2, 0.4),
                new BureaucracyLevel(0.09, 0.08, 0.3).WithCapital(0.3, 0.6),
            };
            var crowd = new BureaucracyCrowd(1.5, 0.6, 0.1, new List<string> { "farm" });
            return new BureaucracyRules(levels, crowd);
        }
    }
}
