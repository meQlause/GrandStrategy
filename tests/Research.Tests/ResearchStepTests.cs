using System.Collections.Generic;
using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Research
{
    [TestFixture]
    public sealed class ResearchStepTests
    {
        private static readonly IReadOnlyDictionary<string, int> NoLeaders = new Dictionary<string, int>();

        [Test]
        public void KnowledgeSplitsEvenlyWithoutFocus()
        {
            ResearchState state = Run(1, NoLeaders);
            Assert.That(state.Knowledge("warhead"), Is.EqualTo(state.Knowledge("reactor")).Within(1e-9));
            Assert.That(state.Knowledge("warhead"), Is.GreaterThan(0.0));
        }

        [Test]
        public void FocusSendsKnowledgeToTheChosenBranch()
        {
            var state = ResearchState.ForCountry(1, "aaa");
            state.SetFocus("warhead", 3.0);
            state.SetFocus("reactor", 1.0);
            double added = TestCatalog.Catalog.Step(state, TestCatalog.Input(1000.0, 100.0), NoLeaders);
            Assert.That(state.Knowledge("warhead"), Is.EqualTo(added * 0.75).Within(1e-9));
        }

        [Test]
        public void TiersUnlockAtTheirThresholds()
        {
            var state = ResearchState.ForCountry(1, "aaa");
            Assert.That(TestCatalog.Warhead.Tier(state), Is.EqualTo(0));
            state.AddKnowledge("warhead", 9.99);
            Assert.That(TestCatalog.Warhead.Tier(state), Is.EqualTo(0));
            state.AddKnowledge("warhead", 0.01);
            Assert.That(TestCatalog.Warhead.Tier(state), Is.EqualTo(1));
            state.AddKnowledge("warhead", 30.0);
            Assert.That(TestCatalog.Warhead.Tier(state), Is.EqualTo(2));
        }

        [Test]
        public void AxisGainsAccumulatePerTierAndFollowTheChosenDirection()
        {
            var plain = ResearchState.ForCountry(1, "aaa");
            plain.AddKnowledge("warhead", 40.0);
            TestCatalog.Warhead.Unlock(plain);
            var heavy = plain.Clone();
            heavy.Choose("warhead", 2, "heavy");
            Assert.That(TestCatalog.Warhead.Attribute("power", plain), Is.EqualTo(4.0));
            Assert.That(TestCatalog.Warhead.Attribute("power", heavy), Is.EqualTo(1.0 + (3.0 * 1.6)));
            Assert.That(TestCatalog.Warhead.Attribute("speed", heavy), Is.EqualTo(1.0 + (1.5 * 0.7)));
        }

        [Test]
        public void TheMergedAttributeIsRefreshedWhenKnowledgeOrDirectionChanges()
        {
            var state = ResearchState.ForCountry(1, "aaa");
            state.AddKnowledge("warhead", 10.0);
            TestCatalog.Warhead.Unlock(state);
            Assert.That(TestCatalog.Warhead.Attribute("power", state), Is.EqualTo(1.0));
            state.AddKnowledge("warhead", 30.0);
            TestCatalog.Warhead.Unlock(state);
            Assert.That(TestCatalog.Warhead.Attribute("power", state), Is.EqualTo(4.0));
            state.Choose("warhead", 2, "heavy");
            Assert.That(TestCatalog.Warhead.Attribute("power", state), Is.EqualTo(1.0 + (3.0 * 1.6)));
        }

        [Test]
        public void LockedTiersGiveNoAttributeAndBranchesWithoutDirectionsUseUnitWeight()
        {
            var state = ResearchState.ForCountry(1, "aaa");
            Assert.That(TestCatalog.Warhead.Attribute("power", state), Is.EqualTo(0.0));
            state.AddKnowledge("reactor", 12.0);
            TestCatalog.Reactor.Unlock(state);
            Assert.That(TestCatalog.Reactor.Attribute("power", state), Is.EqualTo(1.0));
        }

        [Test]
        public void ReachingATierAnotherCountryHasIsCheaper()
        {
            var leaders = new Dictionary<string, int> { ["warhead"] = 2 };
            ResearchState behind = Run(1, leaders);
            ResearchState alone = Run(1, NoLeaders);
            Assert.That(behind.Knowledge("warhead"), Is.EqualTo(alone.Knowledge("warhead") * 1.3).Within(1e-9));
            Assert.That(behind.Knowledge("reactor"), Is.EqualTo(alone.Knowledge("reactor")).Within(1e-9));
        }

        [Test]
        public void SameInputsGiveIdenticalStates()
        {
            ResearchState first = Run(25, NoLeaders);
            ResearchState second = Run(25, NoLeaders);
            Assert.That(first.Knowledge("warhead"), Is.EqualTo(second.Knowledge("warhead")));
        }

        [Test]
        public void CloneIsIndependent()
        {
            ResearchState state = Run(1, NoLeaders);
            state.SetLevel(3);
            ResearchState copy = state.Clone();
            copy.AddKnowledge("warhead", 100.0);
            Assert.That(copy.Level, Is.EqualTo(3));
            Assert.That(state.Knowledge("warhead"), Is.LessThan(copy.Knowledge("warhead")));
        }

        private static ResearchState Run(int years, IReadOnlyDictionary<string, int> leaders)
        {
            var state = ResearchState.ForCountry(1, "aaa");
            for (int year = 0; year < years; year++)
            {
                TestCatalog.Catalog.Step(state, TestCatalog.Input(1000.0, 100.0), leaders);
            }

            return state;
        }
    }
}
