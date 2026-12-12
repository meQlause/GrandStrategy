using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class SocietyForkTests
    {
        [Test]
        public void AForkStepsOnItsOwnAndLeavesTheOriginalAlone()
        {
            SocietyModel model = Model(0.5);
            SocietyModel fork = model.Fork("one");
            Country country = Country();
            for (int year = 0; year < 5; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 0.0 } });
                fork.Step(country);
            }

            Assert.That(fork.Read("one").Stability, Is.LessThan(0.6));
            Assert.That(model.Read("one").Stability, Is.EqualTo(0.6));
        }

        [Test]
        public void PowerWeightsSumToOneAndShiftWithTheDirection()
        {
            IReadOnlyDictionary<string, double> open = Model(0.0).Read("one").Power;
            IReadOnlyDictionary<string, double> closed = Model(1.0).Read("one").Power;
            Assert.That(open.Values.Sum(), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(closed.Values.Sum(), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(open, Is.Not.EqualTo(closed));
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
