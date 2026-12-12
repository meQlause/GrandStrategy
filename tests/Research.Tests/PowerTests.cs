using System.Collections.Generic;
using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Research
{
    [TestFixture]
    public sealed class PowerTests
    {
        [Test]
        public void NoEffectsMeansNoGain()
        {
            var state = ResearchState.ForCountry(1, "aaa");
            state.AddKnowledge("warhead", 40.0);
            TestCatalog.Warhead.Unlock(state);
            Assert.That(TestCatalog.Catalog.Power(state), Is.EqualTo(1.0));
        }

        [Test]
        public void AnEffectAddsItsScaleTimesTheBranchAttribute()
        {
            var effects = new List<MilitaryEffect> { new MilitaryEffect("warhead", "power", 0.5) };
            var links = new ResearchLinks("edu", "money", 0, effects);
            var catalog = new ResearchCatalog(TestCatalog.Tuning, new[] { TestCatalog.Warhead }, links);
            var state = ResearchState.ForCountry(1, "aaa");
            state.AddKnowledge("warhead", 40.0);
            TestCatalog.Warhead.Unlock(state);
            Assert.That(catalog.Power(state), Is.EqualTo(1.0 + (0.5 * 4.0)).Within(1e-9));
        }
    }
}
