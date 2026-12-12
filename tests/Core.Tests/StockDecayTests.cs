using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class StockDecayTests
    {
        [Test]
        public void DecayIsProportionalToTheStock()
        {
            var ledger = new StockLedger();
            ledger.Add("capital", 100);
            ledger.Add("ore", 50);
            StockDecay.Apply(ledger, new Dictionary<string, double> { { "capital", 0.1 } });
            Assert.That(ledger.Get("capital"), Is.EqualTo(90).Within(1e-9));
            Assert.That(ledger.Get("ore"), Is.EqualTo(50));
        }

        [Test]
        public void RepeatedDecayConvergesToZeroWithoutGoingNegative()
        {
            var ledger = new StockLedger();
            ledger.Add("capital", 100);
            for (int year = 0; year < 500; year++)
            {
                StockDecay.Apply(ledger, new Dictionary<string, double> { { "capital", 0.5 } });
            }

            Assert.That(ledger.Get("capital"), Is.GreaterThanOrEqualTo(0));
            Assert.That(ledger.Get("capital"), Is.LessThan(1e-6));
        }

        [Test]
        public void IdleShareIsWhatTheAllocationLeavesOfThePool()
        {
            var ledger = new StockLedger();
            ledger.Add("worker", 200);
            var country = new Country("one", ledger, new Dictionary<string, double>(), new List<Province>());
            Assert.That(country.IdleShare("worker"), Is.EqualTo(0));
            var allocation = new Allocation();
            allocation.Claim("worker", 150);
            country.RecordUse(allocation);
            Assert.That(country.IdleShare("worker"), Is.EqualTo(0.25).Within(1e-9));
        }
    }
}
