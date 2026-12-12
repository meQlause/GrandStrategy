using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class DebtRuleTests
    {
        [Test]
        public void DeficitIsFinancedByDebtWhenThereIsNoReserve()
        {
            TreasuryPosition after = DebtRule.Settle(new TreasuryPosition(100.0, 0.0, 0.0, 0.0), 30.0, 50.0, true);
            Assert.That(after.Debt, Is.EqualTo(130.0).Within(1e-9));
        }

        [Test]
        public void DeficitDrawsOnTheReserveBeforeBorrowing()
        {
            TreasuryPosition after = DebtRule.Settle(new TreasuryPosition(100.0, 20.0, 0.0, 0.0), 30.0, 50.0, true);
            Assert.That(after.Reserve, Is.EqualTo(0.0).Within(1e-9));
            Assert.That(after.Debt, Is.EqualTo(110.0).Within(1e-9));
        }

        [Test]
        public void SurplusRepaysDebtThenFillsTheReserve()
        {
            TreasuryPosition after = DebtRule.Settle(new TreasuryPosition(10.0, 0.0, 0.0, 0.0), -30.0, 50.0, true);
            Assert.That(after.Debt, Is.EqualTo(0.0).Within(1e-9));
            Assert.That(after.Reserve, Is.EqualTo(20.0).Within(1e-9));
        }

        [Test]
        public void ReserveAboveTheCapOverflowsIntoTheStateFund()
        {
            TreasuryPosition after = DebtRule.Settle(new TreasuryPosition(0.0, 45.0, 0.0, 0.0), -30.0, 50.0, true);
            Assert.That(after.Reserve, Is.EqualTo(50.0).Within(1e-9));
            Assert.That(after.Overflow, Is.EqualTo(25.0).Within(1e-9));
        }

        [Test]
        public void WithoutBorrowingTheUnfundedDeficitIsRecordedAsUnpaid()
        {
            TreasuryPosition after = DebtRule.Settle(new TreasuryPosition(100.0, 10.0, 0.0, 0.0), 30.0, 50.0, false);
            Assert.That(after.Unpaid, Is.EqualTo(20.0).Within(1e-9));
            Assert.That(after.Reserve, Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void BorrowingLeavesNothingUnpaid()
        {
            TreasuryPosition after = DebtRule.Settle(new TreasuryPosition(100.0, 10.0, 0.0, 0.0), 30.0, 50.0, true);
            Assert.That(after.Unpaid, Is.EqualTo(0.0));
        }

        [Test]
        public void WithoutBorrowingTheShortfallIsNotAddedToDebt()
        {
            TreasuryPosition after = DebtRule.Settle(new TreasuryPosition(100.0, 0.0, 0.0, 0.0), 30.0, 50.0, false);
            Assert.That(after.Debt, Is.EqualTo(100.0));
        }
    }
}
