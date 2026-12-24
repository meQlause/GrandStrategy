using System;
using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class PairedSeriesTests
    {
        [Test]
        public void EveryAddedPointIsReadBackInOrder()
        {
            PairedSeries<StatSample> series = Filled(300);
            Assert.That(series, Has.Count.EqualTo(300));
            Assert.That(series.Select(item => item.Week), Is.EqualTo(Enumerable.Range(0, 300)));
            Assert.That(series[299].Value, Is.EqualTo(149.5));
        }

        [Test]
        public void AddingNeverChangesTheOlderSeries()
        {
            PairedSeries<StatSample> older = Filled(40);
            PairedSeries<StatSample> newer = older.With(40, 7.0);
            Assert.That(older, Has.Count.EqualTo(40));
            Assert.That(newer, Has.Count.EqualTo(41));
        }

        [Test]
        public void TwoBranchesOfOneSeriesKeepTheirOwnPoints()
        {
            PairedSeries<StatSample> root = Filled(40);
            PairedSeries<StatSample> left = root.With(40, 1.0).With(41, 2.0);
            PairedSeries<StatSample> right = root.With(40, 3.0).With(41, 4.0);
            Assert.That((left[40].Value, left[41].Value), Is.EqualTo((1.0, 2.0)));
            Assert.That((right[40].Value, right[41].Value), Is.EqualTo((3.0, 4.0)));
        }

        [Test]
        public void SkippedPointsAreGoneAndReadingPastTheEndIsRefused()
        {
            PairedSeries<StatSample> series = Filled(30).Skip(4);
            Assert.That(series[0].Week, Is.EqualTo(4));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = series[26]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = series[-1]);
        }

        private static PairedSeries<StatSample> Filled(int count)
        {
            var series = new PairedSeries<StatSample>((week, value) => new StatSample(week, value));
            for (int index = 0; index < count; index++)
            {
                series = series.With(index, index / 2.0);
            }

            return series;
        }
    }
}
