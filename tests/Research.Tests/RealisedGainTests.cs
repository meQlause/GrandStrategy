using System.Collections.Generic;
using System.Linq;
using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Research
{
    [TestFixture]
    public sealed class RealisedGainTests
    {
        private static readonly string[] Axes = { "power", "speed", "reach" };
        private static readonly int[] Tiers = { 1, 2 };

        [Test]
        public void SameSeedAndCountryGiveSameGains()
        {
            Assert.That(Gains(Unlocked(7, "aaa", 100.0)), Is.EqualTo(Gains(Unlocked(7, "aaa", 100.0))));
        }

        [Test]
        public void DifferentCountriesGetDifferentGainsInsideTheInterval()
        {
            List<double> first = Gains(Unlocked(7, "aaa", 100.0));
            List<double> second = Gains(Unlocked(7, "bbb", 100.0));
            Assert.That(second, Is.Not.EqualTo(first));
            Assert.That(first.Concat(second), Has.All.InRange(1.0, 3.0));
        }

        [Test]
        public void ZeroWidthIntervalIsTheFixedValue()
        {
            ResearchState state = ResearchState.ForCountry(7, "aaa");
            state.AddKnowledge("warhead", 40.0);
            TestCatalog.Warhead.Unlock(state);
            Assert.That(state.Realised("warhead", 2, "power"), Is.EqualTo(3.0));
        }

        [Test]
        public void GainsAreDrawnOnceAndSurviveMoreKnowledge()
        {
            ResearchState state = Unlocked(7, "aaa", 10.0);
            double before = state.Realised("wide", 1, "power");
            state.AddKnowledge("wide", 100.0);
            TestCatalog.Wide.Unlock(state);
            Assert.That(state.Realised("wide", 1, "power"), Is.EqualTo(before));
            Assert.That(state.Realised("wide", 2, "power"), Is.GreaterThan(0.0));
        }

        [Test]
        public void ForecastCloneKeepsGainsAndIsIsolated()
        {
            ResearchState state = Unlocked(7, "aaa", 10.0);
            ResearchState forecast = state.Clone();
            Assert.That(forecast.Realised("wide", 1, "power"), Is.EqualTo(state.Realised("wide", 1, "power")));
            forecast.AddKnowledge("wide", 100.0);
            TestCatalog.Wide.Unlock(forecast);
            Assert.That(forecast.HasRealised("wide", 2), Is.True);
            Assert.That(state.HasRealised("wide", 2), Is.False);
            Assert.That(TestCatalog.Wide.Attribute("power", state), Is.EqualTo(state.Realised("wide", 1, "power")));
        }

        private static ResearchState Unlocked(long seed, string country, double knowledge)
        {
            ResearchState state = ResearchState.ForCountry(seed, country);
            state.AddKnowledge("wide", knowledge);
            TestCatalog.Wide.Unlock(state);
            return state;
        }

        private static List<double> Gains(ResearchState state)
        {
            return Axes.SelectMany(axis => Tiers.Select(tier => state.Realised("wide", tier, axis))).ToList();
        }
    }
}
