using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Research
{
    [TestFixture]
    public sealed class ResearchTuningTests
    {
        private static readonly ResearchTuning Tuning = TestCatalog.Tuning;

        [Test]
        public void MoneyWithoutEducatedPeopleYieldsNothing()
        {
            Assert.That(Tuning.Knowledge(TestCatalog.Input(0.0, 1e9)), Is.EqualTo(0.0));
        }

        [Test]
        public void MoreMoneyNeverLowersOutput()
        {
            double low = Tuning.Knowledge(TestCatalog.Input(1000.0, 50.0));
            double high = Tuning.Knowledge(TestCatalog.Input(1000.0, 500.0));
            Assert.That(high, Is.GreaterThan(low));
        }

        [Test]
        public void MoneyHasDiminishingReturnsWhenResearchersAreFew()
        {
            double first = Tuning.Knowledge(TestCatalog.Input(250.0, 500.0));
            double second = Tuning.Knowledge(TestCatalog.Input(250.0, 1000.0));
            double huge = Tuning.Knowledge(TestCatalog.Input(250.0, 2000.0));
            double gap = Tuning.Knowledge(TestCatalog.Input(250.0, 4000.0));
            Assert.That(gap - huge, Is.LessThan(huge - second));
            Assert.That(huge - second, Is.LessThan(second - first));
        }

        [Test]
        public void OutputIsBoundedByStaffTimesTheMoneyCeiling()
        {
            double staff = 250.0 * 0.05;
            double ceiling = staff * (1.0 + 0.5) * (1.0 + 1.5);
            double output = Tuning.Knowledge(TestCatalog.Input(250.0, 1e12));
            Assert.That(output, Is.LessThan(ceiling).And.GreaterThan(ceiling * 0.99));
        }

        [Test]
        public void PeopleBindMoney()
        {
            double manyLowMoney = Tuning.Knowledge(TestCatalog.Input(4000.0, 20.0));
            double fewHugeMoney = Tuning.Knowledge(TestCatalog.Input(250.0, 2000.0));
            double balanced = Tuning.Knowledge(TestCatalog.Input(1000.0, 100.0));
            Assert.That(manyLowMoney, Is.GreaterThan(fewHugeMoney));
            Assert.That(balanced, Is.GreaterThan(fewHugeMoney));
            Assert.That(balanced, Is.LessThan(manyLowMoney));
        }

        [Test]
        public void MoneyPullsExtraResearchersUpToTheCap()
        {
            double baseline = 1000.0 * 0.05;
            double none = Tuning.Researchers(TestCatalog.Input(1000.0, 0.0));
            double funded = Tuning.Researchers(TestCatalog.Input(1000.0, 1e9));
            Assert.That(none, Is.EqualTo(baseline));
            Assert.That(funded, Is.GreaterThan(baseline).And.LessThanOrEqualTo(baseline * 1.5));
        }

        [Test]
        public void BrainGainAddsResearchersDirectly()
        {
            var input = new ResearchInput(1000.0, 0.0, 12.0, 1.0);
            Assert.That(Tuning.Researchers(input), Is.EqualTo(62.0));
        }

        [Test]
        public void PeriodShareScalesOutputLinearly()
        {
            double year = Tuning.Knowledge(new ResearchInput(1000.0, 100.0, 0.0, 1.0));
            double month = Tuning.Knowledge(new ResearchInput(1000.0, 100.0, 0.0, 1.0 / 12.0));
            Assert.That(month * 12.0, Is.EqualTo(year).Within(1e-9));
        }

        [Test]
        public void BudgetLevelMapsToGdpShareAndClamps()
        {
            Assert.That(Tuning.Budget(1, 1000.0), Is.EqualTo(20.0));
            Assert.That(Tuning.Budget(9, 1000.0), Is.EqualTo(20.0));
            Assert.That(Tuning.Budget(-3, 1000.0), Is.EqualTo(5.0));
        }
    }
}
