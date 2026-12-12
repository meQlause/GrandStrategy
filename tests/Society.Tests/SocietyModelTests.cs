using System.Collections.Generic;
using GS.Core;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class SocietyModelTests
    {
        [Test]
        public void StartsFromTheProfile()
        {
            SocietyReading reading = Model(0.5).Read("one");
            Assert.That(reading.Stability, Is.EqualTo(0.6));
            Assert.That(reading.Band, Is.EqualTo("high"));
            Assert.That(reading.Direction, Is.EqualTo(0.5));
        }

        [Test]
        public void HungryCountryLosesStabilityApplyPenaltiesAndEmigrates()
        {
            SocietyModel model = Model(0.0);
            Country country = Country();
            for (int year = 0; year < 5; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 0.0 } });
                model.Step(country);
            }

            SocietyReading reading = model.Read("one");
            Assert.That(reading.Stability, Is.LessThan(0.6));
            Assert.That(reading.Emigrants, Is.GreaterThan(0.0));
            Assert.That(country.Ledger.Get("pop"), Is.LessThan(1000.0));
            Assert.That(country.Modifiers.Resolve("farm", 10.0), Is.LessThan(10.0));
            Assert.That(reading.Levels["food"], Is.EqualTo(0.0));
        }

        [Test]
        public void ExtremeFlagNeedsManyConsecutiveLowYears()
        {
            SocietyModel model = Model(0.0);
            Country country = Country();
            var seen = new List<bool>();
            for (int year = 0; year < 40; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 0.0 } });
                model.Step(country);
                seen.Add(model.Read("one").IsExtreme);
            }

            Assert.That(seen[0], Is.False);
            Assert.That(seen[39], Is.True);
        }

        [Test]
        public void WellFedCountryKeepsPopulationAndFullProductivity()
        {
            SocietyModel model = Model(0.0);
            Country country = Country();
            country.Coverage.Record(new Dictionary<string, double> { { "food", 1.0 } });
            model.Step(country);
            Assert.That(model.Read("one").Emigrants, Is.EqualTo(0.0));
            Assert.That(country.Modifiers.Resolve("farm", 10.0), Is.EqualTo(10.0));
        }

        private static Country Country()
        {
            var ledger = new StockLedger();
            ledger.Add("pop", 1000.0);
            return new Country("one", ledger, new Dictionary<string, double>(), new List<Province>());
        }

        private static SocietyModel Model(double direction)
        {
            var profiles = new Dictionary<string, SocialProfile> { { "one", TestRules.Profile(direction) } };
            return new SocietyModel(new SocietySetup(TestRules.Rules(), profiles), "pop");
        }
    }
}
