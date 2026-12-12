using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class AssetValueTests
    {
        private readonly AssetValue _asset = new AssetValue("kesehatan", 0.5, 2.0);

        [Test]
        public void TheLevelIsHalfWhenTheStockEqualsTheHalfOfAnnualOutput()
        {
            Assert.That(_asset.Level(200.0, 100.0), Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void TheLevelSaturatesBelowOneAndRisesWithTheStock()
        {
            double low = _asset.Level(50.0, 100.0);
            double high = _asset.Level(5000.0, 100.0);
            Assert.That(low, Is.LessThan(_asset.Level(100.0, 100.0)));
            Assert.That(high, Is.GreaterThan(0.9).And.LessThan(1.0));
        }

        [Test]
        public void NoOutputMeansNoLevel()
        {
            Assert.That(_asset.Level(100.0, 0.0), Is.EqualTo(0.0));
        }

        [Test]
        public void AnOutputThatGrowsDilutesTheSameStock()
        {
            Assert.That(_asset.Level(100.0, 200.0), Is.LessThan(_asset.Level(100.0, 100.0)));
        }
    }
}
