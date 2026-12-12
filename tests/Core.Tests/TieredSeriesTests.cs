using System.Collections.Generic;
using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class TieredSeriesTests
    {
        [Test]
        public void StoredSamplesStayBoundedWhileTheYearsGrow()
        {
            Assert.That(Filled(52 * 40).Count, Is.LessThan(100));
        }

        [Test]
        public void SamplesStayInTimeOrderAndTheNewestWeekIsExact()
        {
            List<StatSample> samples = Filled(500).Samples.ToList();
            Assert.That(samples.Select(item => item.Week), Is.Ordered);
            Assert.That(samples[samples.Count - 1].Value, Is.EqualTo(499.0));
        }

        [Test]
        public void FoldingKeepsTheAverageOfTheFoldedWeeks()
        {
            StatSample oldest = Filled(500).Samples.First();
            Assert.That(oldest.Value, Is.EqualTo(oldest.Week + 25.5).Within(1e-9));
        }

        private static TieredSeries Filled(int weeks)
        {
            var series = new TieredSeries(new HistoryRules(8, 4, 1, 3));
            for (int week = 0; week < weeks; week++)
            {
                series.Add(week, week);
            }

            return series;
        }
    }
}
