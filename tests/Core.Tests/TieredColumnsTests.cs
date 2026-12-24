using System.Collections.Generic;
using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class TieredColumnsTests
    {
        [Test]
        public void StoredSamplesStayBoundedWhileTheYearsGrow()
        {
            Assert.That(Filled(52 * 40).Samples(0).Count(), Is.LessThan(100));
        }

        [Test]
        public void SamplesStayInTimeOrderAndTheNewestWeekIsExact()
        {
            List<StatSample> samples = Filled(500).Samples(0).ToList();
            Assert.That(samples.Select(item => item.Week), Is.Ordered);
            Assert.That(samples[samples.Count - 1].Value, Is.EqualTo(499.0));
        }

        [Test]
        public void FoldingKeepsTheAverageOfTheFoldedWeeks()
        {
            StatSample oldest = Filled(500).Samples(0).First();
            Assert.That(oldest.Value, Is.EqualTo(oldest.Week + 25.5).Within(1e-9));
        }

        [Test]
        public void ColumnsAreFoldedApartFromEachOther()
        {
            TieredColumns columns = Filled(500);
            double[] plain = columns.Samples(0).Select(item => -2.0 * item.Value).ToArray();
            Assert.That(columns.Samples(1).Select(item => item.Value), Is.EqualTo(plain).Within(1e-9));
        }

        private static TieredColumns Filled(int weeks)
        {
            var columns = new TieredColumns(new HistoryRules(8, 4, 1, 3));
            for (int week = 0; week < weeks; week++)
            {
                columns.Add(week, new[] { week, -2.0 * week });
            }

            return columns;
        }
    }
}
