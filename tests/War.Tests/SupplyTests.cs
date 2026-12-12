using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class SupplyTests
    {
        [Test]
        public void AFullyCoveredForceHasRatioOne()
        {
            var ledger = new StockLedger();
            ledger.Add(WarFixture.Ammo, 100.0);
            ledger.Add(WarFixture.Fuel, 100.0);
            Assert.That(Supply.Ratio(ledger, WarFixture.Rules(), 100.0), Is.EqualTo(1.0));
        }

        [Test]
        public void TheScarcerOfAmmoAndFuelSetsTheRatio()
        {
            var ledger = new StockLedger();
            ledger.Add(WarFixture.Ammo, 100.0);
            ledger.Add(WarFixture.Fuel, 1.0);
            Assert.That(Supply.Ratio(ledger, WarFixture.Rules(), 100.0), Is.EqualTo(0.2).Within(1e-9));
        }

        [Test]
        public void AnEmptyDepotFallsToTheFloorFactor()
        {
            var ledger = new StockLedger();
            double ratio = Supply.Ratio(ledger, WarFixture.Rules(), 10.0);
            Assert.That(ratio, Is.EqualTo(0.0));
            Assert.That(Supply.Factor(ratio, WarFixture.Rules()), Is.EqualTo(0.2).Within(1e-9));
        }

        [Test]
        public void ConsumingTakesAmmoAndFuelPerTroopWeek()
        {
            var ledger = new StockLedger();
            ledger.Add(WarFixture.Ammo, 100.0);
            ledger.Add(WarFixture.Fuel, 100.0);
            Supply.Consume(ledger, WarFixture.Rules(), 100.0);
            Assert.That(ledger.Get(WarFixture.Ammo), Is.EqualTo(90.0).Within(1e-9));
            Assert.That(ledger.Get(WarFixture.Fuel), Is.EqualTo(95.0).Within(1e-9));
        }
    }
}
