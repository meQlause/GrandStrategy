using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class RecipeRunnerTests
    {
        [Test]
        public void RunsAtCapacityWhenNothingLimits()
        {
            StockLedger ledger = Ledger(100, 100);
            var allocation = new Allocation();
            RecipeRun run = RecipeRunner.Run(Bread(), ledger, 10, allocation);
            Assert.That(run.Rate, Is.EqualTo(10));
            Assert.That(run.LimitingStockId, Is.Null);
            Assert.That(ledger.Get("grain"), Is.EqualTo(80));
            Assert.That(ledger.Get("bread"), Is.EqualTo(0));
            allocation.Settle(ledger);
            Assert.That(ledger.Get("bread"), Is.EqualTo(30));
            Assert.That(ledger.Get("worker"), Is.EqualTo(100));
        }

        [Test]
        public void ScarcestInputScalesRunDown()
        {
            StockLedger ledger = Ledger(8, 100);
            var allocation = new Allocation();
            RecipeRun run = RecipeRunner.Run(Bread(), ledger, 10, allocation);
            allocation.Settle(ledger);
            Assert.That(run.Rate, Is.EqualTo(4));
            Assert.That(run.LimitingStockId, Is.EqualTo("grain"));
            Assert.That(ledger.Get("grain"), Is.EqualTo(0));
            Assert.That(ledger.Get("bread"), Is.EqualTo(12));
        }

        [Test]
        public void ScarcestRequirementLimitsWithoutBeingConsumed()
        {
            StockLedger ledger = Ledger(100, 3);
            RecipeRun run = RecipeRunner.Run(Bread(), ledger, 10, new Allocation());
            Assert.That(run.Rate, Is.EqualTo(3));
            Assert.That(run.LimitingStockId, Is.EqualTo("worker"));
            Assert.That(ledger.Get("worker"), Is.EqualTo(3));
        }

        [Test]
        public void ZeroCapacityDoesNothing()
        {
            StockLedger ledger = Ledger(100, 100);
            var allocation = new Allocation();
            RecipeRun run = RecipeRunner.Run(Bread(), ledger, -5, allocation);
            allocation.Settle(ledger);
            Assert.That(run.Rate, Is.EqualTo(0));
            Assert.That(ledger.Get("bread"), Is.EqualTo(0));
        }

        [Test]
        public void SharedRequirementIsAllocatedNotReused()
        {
            StockLedger ledger = Ledger(100, 8);
            var allocation = new Allocation();
            RecipeRun first = RecipeRunner.Run(Bread(), ledger, 5, allocation);
            RecipeRun second = RecipeRunner.Run(Bread(), ledger, 5, allocation);
            Assert.That(first.Rate, Is.EqualTo(5));
            Assert.That(second.Rate, Is.EqualTo(3));
            Assert.That(second.LimitingStockId, Is.EqualTo("worker"));
            Assert.That(allocation.Totals["worker"], Is.EqualTo(8));
            Assert.That(ledger.Get("worker"), Is.EqualTo(8));
        }

        private static Recipe Bread()
        {
            var inputs = new Dictionary<string, double> { { "grain", 2.0 } };
            var outputs = new Dictionary<string, double> { { "bread", 3.0 } };
            var needs = new Dictionary<string, double> { { "worker", 1.0 } };
            var flows = new RecipeFlows(inputs, outputs, needs);
            return new Recipe("baking", TickTier.Monthly, flows, 0);
        }

        private static StockLedger Ledger(double grain, double worker)
        {
            var ledger = new StockLedger();
            ledger.Add("grain", grain);
            ledger.Add("worker", worker);
            return ledger;
        }
    }
}
