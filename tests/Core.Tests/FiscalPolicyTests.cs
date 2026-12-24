using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;
using Ranges = System.Collections.Generic.Dictionary<string, GS.Core.LeverRange>;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class FiscalPolicyTests
    {
        private static readonly string[] Names = { "a", "b", "c" };

        [Test]
        public void LeversListTheValueLookedUpFromTheStoredIndex()
        {
            IReadOnlyDictionary<string, double> levers = New().Levers();
            Assert.That(levers[FiscalPolicy.IncomeTax], Is.EqualTo(0.2));
            Assert.That(levers[FiscalPolicy.ConsumptionTax], Is.EqualTo(0.05));
            Assert.That(levers["budget:health"], Is.EqualTo(0.03));
            Assert.That(New().Steps[FiscalPolicy.IncomeTax], Is.EqualTo(1));
        }

        [Test]
        public void OneLeverReadsAsInTheListOrFallsBackWhenUnknown()
        {
            FiscalPolicy policy = New();
            Assert.That(policy.Lever("budget:health", 0.5), Is.EqualTo(policy.Levers()["budget:health"]));
            Assert.That(policy.Lever("tidak_ada", 0.5), Is.EqualTo(0.5));
        }

        [Test]
        public void WithChangesOnlyTheNamedTargetsAndKeepsTheDebtAndCorporateRates()
        {
            var changes = new Dictionary<string, int> { { FiscalPolicy.IncomeTax, 2 }, { "budget:health", 0 } };
            FiscalPolicy next = New().With(changes);
            Assert.That(next.Taxes.Income, Is.EqualTo(0.25));
            Assert.That(next.Taxes.Consumption, Is.EqualTo(0.05));
            Assert.That(next.Taxes.Corporate["farm"], Is.EqualTo(0.1));
            Assert.That(next.Budget["health"], Is.EqualTo(0.0));
            Assert.That(next.Budget["welfare"], Is.EqualTo(0.04));
            Assert.That(next.InitialDebt, Is.EqualTo(7.0));
        }

        [Test]
        public void WithLeavesTheOriginalPolicyUntouched()
        {
            FiscalPolicy policy = New();
            policy.With(new Dictionary<string, int> { { FiscalPolicy.IncomeTax, 2 } });
            Assert.That(policy.Taxes.Income, Is.EqualTo(0.2));
            Assert.That(policy.Steps[FiscalPolicy.IncomeTax], Is.EqualTo(1));
        }

        private static LeverRange Range(double low, double mid, double high)
        {
            return new LeverRange(new[] { low, mid, high }, Names);
        }

        private static FiscalPolicy New()
        {
            var ranges = new Ranges
            {
                { FiscalPolicy.IncomeTax, Range(0.1, 0.2, 0.25) },
                { FiscalPolicy.ConsumptionTax, Range(0.05, 0.1, 0.2) },
                { "budget:welfare", Range(0.0, 0.04, 0.1) },
                { "budget:health", Range(0.0, 0.03, 0.1) },
            };
            var steps = new Dictionary<string, int>
            {
                { FiscalPolicy.IncomeTax, 1 },
                { FiscalPolicy.ConsumptionTax, 0 },
                { "budget:welfare", 1 },
                { "budget:health", 1 },
            };
            var corporate = new Dictionary<string, double> { { "farm", 0.1 } };
            return new FiscalPolicy(new PolicyLevels(ranges, steps), corporate, 0.0, 7.0);
        }
    }
}
