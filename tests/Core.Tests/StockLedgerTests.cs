using System;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class StockLedgerTests
    {
        [Test]
        public void AddThenGetReturnsSum()
        {
            var ledger = new StockLedger();
            ledger.Add("pangan", 5);
            ledger.Add("pangan", 2.5);
            Assert.That(ledger.Get("pangan"), Is.EqualTo(7.5));
        }

        [Test]
        public void UnknownStockIsZero()
        {
            Assert.That(new StockLedger().Get("none"), Is.EqualTo(0.0));
        }

        [Test]
        public void RemoveReturnsOnlyWhatWasAvailableAndNeverGoesNegative()
        {
            var ledger = new StockLedger();
            ledger.Add("energi", 3);
            double taken = ledger.Remove("energi", 10);
            Assert.That(taken, Is.EqualTo(3));
            Assert.That(ledger.Get("energi"), Is.EqualTo(0));
        }

        [TestCase(-1.0)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void InvalidAmountsAreRejected(double amount)
        {
            var ledger = new StockLedger();
            Assert.Throws<ArgumentOutOfRangeException>(() => ledger.Add("x", amount));
            Assert.Throws<ArgumentOutOfRangeException>(() => ledger.Remove("x", amount));
        }
    }
}
