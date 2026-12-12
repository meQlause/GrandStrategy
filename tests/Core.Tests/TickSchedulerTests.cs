using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class TickSchedulerTests
    {
        [Test]
        public void WeekZeroFiresEverything()
        {
            TickInfo info = TickScheduler.Resolve(0);
            Assert.That(info.Year, Is.EqualTo(2000));
            Assert.That(info.Fires(TickTier.Weekly), Is.True);
            Assert.That(info.Fires(TickTier.Monthly), Is.True);
            Assert.That(info.Fires(TickTier.Yearly), Is.True);
        }

        [Test]
        public void MonthBoundariesFollowFixedWeeks()
        {
            int[] expected = { 0, 5, 9, 13, 18, 22, 26, 31, 35, 39, 44, 48 };
            var actual = new System.Collections.Generic.List<int>();
            for (int week = 0; week < TickScheduler.WeeksPerYear; week++)
            {
                if (TickScheduler.Resolve(week).Fires(TickTier.Monthly))
                {
                    actual.Add(week);
                }
            }

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void YearBoundaryFiresYearlyOnce()
        {
            Assert.That(TickScheduler.Resolve(51).Fires(TickTier.Yearly), Is.False);
            Assert.That(TickScheduler.Resolve(52).Fires(TickTier.Yearly), Is.True);
            Assert.That(TickScheduler.Resolve(52).Year, Is.EqualTo(2001));
            Assert.That(TickScheduler.Resolve(53).Fires(TickTier.Yearly), Is.False);
        }

        [Test]
        public void Reaches2500AfterTwentySixThousandWeeks()
        {
            Assert.That(TickScheduler.Resolve(25999).Year, Is.EqualTo(2499));
            Assert.That(TickScheduler.Resolve(26000).Year, Is.EqualTo(2500));
            Assert.That(TickScheduler.Resolve(26000).Fires(TickTier.Yearly), Is.True);
        }

        [Test]
        public void TwelveMonthlyAndOneYearlyTickPerYear()
        {
            int monthly = 0;
            int yearly = 0;
            for (long week = 0; week < 26000; week++)
            {
                TickInfo info = TickScheduler.Resolve(week);
                monthly += info.Fires(TickTier.Monthly) ? 1 : 0;
                yearly += info.Fires(TickTier.Yearly) ? 1 : 0;
            }

            Assert.That(monthly, Is.EqualTo(500 * 12));
            Assert.That(yearly, Is.EqualTo(500));
        }
    }
}
