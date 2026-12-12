using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class CoverageTrackerTests
    {
        [Test]
        public void AverageIsTheMeanOfRecordedSamples()
        {
            var tracker = new CoverageTracker();
            tracker.Record(new Dictionary<string, double> { { "food", 1.0 } });
            tracker.Record(new Dictionary<string, double> { { "food", 0.5 } });
            Assert.That(tracker.Average("food"), Is.EqualTo(0.75).Within(1e-9));
        }

        [Test]
        public void ResetAndUnknownStocksGiveZero()
        {
            var tracker = new CoverageTracker();
            tracker.Record(new Dictionary<string, double> { { "food", 1.0 } });
            tracker.Reset();
            Assert.That(tracker.Average("food"), Is.EqualTo(0.0));
            Assert.That(tracker.Average("ghost"), Is.EqualTo(0.0));
        }
    }
}
