using System.Linq;
using GS.Core;
using GS.Events;
using NUnit.Framework;

namespace GS.Tests.Events
{
    [TestFixture]
    public sealed class EventEngineTests
    {
        [Test]
        public void TriggerFiresOnlyWhenTheConditionHolds()
        {
            var engine = new EventEngine(TestCatalog.Make(2, TestCatalog.Event("e", EventScope.Country, 1.0, 0)), 1);
            Assert.That(engine.Spawn(new FakeState().Scope(EventScope.Country, "aaa"), 1), Is.Empty);
            Assert.That(engine.Spawn(Hot("aaa"), 2), Has.Count.EqualTo(1));
        }

        [Test]
        public void ZeroWeightNeverFires()
        {
            var engine = new EventEngine(TestCatalog.Make(2, TestCatalog.Event("e", EventScope.Country, 0.0, 0)), 1);
            for (int tick = 0; tick < 50; tick++)
            {
                Assert.That(engine.Spawn(Hot("aaa"), tick), Is.Empty);
            }
        }

        [Test]
        public void ChoiceAddsAModifierThatExpires()
        {
            var engine = new EventEngine(TestCatalog.Make(2, TestCatalog.Event("e", EventScope.Country, 1.0, 0)), 1);
            EventInstance raised = engine.Spawn(Hot("aaa"), 0).Single();
            EventResolution result = engine.Choose(raised.InstanceId, "a", 0);
            Assert.That(result.StockChanges["money"], Is.EqualTo(-10.0));
            Modifier live = engine.ModifiersFor("aaa", 5).Single();
            Assert.That(live.Multiplier, Is.EqualTo(1.5));
            Assert.That(live.Addend, Is.EqualTo(2.0));
            Assert.That(engine.ModifiersFor("aaa", 10), Is.Empty);
            engine.Expire(10);
            Assert.That(engine.ModifiersFor("aaa", 0), Is.Empty);
        }

        [Test]
        public void FadingEffectShrinksAndPermanentStays()
        {
            var engine = new EventEngine(TestCatalog.Make(2, TestCatalog.Event("e", EventScope.Country, 1.0, 0)), 1);
            EventInstance raised = engine.Spawn(Hot("aaa"), 0).Single();
            engine.Choose(raised.InstanceId, "b", 0);
            Assert.That(engine.ModifiersFor("aaa", 5).Single().Multiplier, Is.EqualTo(1.25).Within(1e-9));
            Assert.That(engine.ModifiersFor("aaa", 10), Is.Empty);
        }

        [Test]
        public void CooldownBlocksUntilItHasElapsed()
        {
            var engine = new EventEngine(TestCatalog.Make(2, TestCatalog.Event("e", EventScope.Country, 1.0, 20)), 1);
            EventInstance first = engine.Spawn(Hot("aaa"), 0).Single();
            engine.Choose(first.InstanceId, "a", 0);
            Assert.That(engine.Spawn(Hot("aaa"), 19), Is.Empty);
            Assert.That(engine.Spawn(Hot("aaa"), 20), Has.Count.EqualTo(1));
        }

        [Test]
        public void PendingEventIsNotRaisedTwice()
        {
            var engine = new EventEngine(TestCatalog.Make(2, TestCatalog.Event("e", EventScope.Country, 1.0, 0)), 1);
            engine.Spawn(Hot("aaa"), 0);
            Assert.That(engine.Spawn(Hot("aaa"), 1), Is.Empty);
            Assert.That(engine.Pending, Has.Count.EqualTo(1));
        }

        [Test]
        public void ChoiceSchedulesAFollowUpEvenWithoutItsOwnTrigger()
        {
            EventDefinition first = TestCatalog.Chained("first", "second", 3);
            EventDefinition second = TestCatalog.Event("second", EventScope.Country, 0.0, 0);
            var engine = new EventEngine(TestCatalog.Make(3, first, second), 1);
            var cold = new FakeState().Scope(EventScope.Country, "aaa");
            EventInstance raised = engine.Spawn(Hot("aaa"), 0).Single();
            engine.Choose(raised.InstanceId, "go", 0);
            Assert.That(engine.Spawn(cold, 2), Is.Empty);
            Assert.That(engine.Spawn(cold, 3).Single().Definition.EventId, Is.EqualTo("second"));
        }

        [Test]
        public void ChoosingTheNoFollowUpBranchLeavesTheChainDormant()
        {
            EventDefinition first = TestCatalog.Chained("first", "second", 1);
            EventDefinition second = TestCatalog.Event("second", EventScope.Country, 0.0, 0);
            var engine = new EventEngine(TestCatalog.Make(3, first, second), 1);
            engine.Choose(engine.Spawn(Hot("aaa"), 0).Single().InstanceId, "stay", 0);
            Assert.That(engine.Spawn(new FakeState().Scope(EventScope.Country, "aaa"), 5), Is.Empty);
        }

        [Test]
        public void UnknownChoiceIsRejected()
        {
            var engine = new EventEngine(TestCatalog.Make(2, TestCatalog.Event("e", EventScope.Country, 1.0, 0)), 1);
            EventInstance raised = engine.Spawn(Hot("aaa"), 0).Single();
            Assert.Throws<System.ArgumentException>(() => engine.Choose(raised.InstanceId, "zzz", 0));
            Assert.Throws<System.ArgumentException>(() => engine.Choose("nope", "a", 0));
        }

        private static FakeState Hot(params string[] countries)
        {
            var state = new FakeState().Scope(EventScope.Country, countries);
            foreach (string id in countries)
            {
                state.Set(id, TestCatalog.Metric, 5.0);
            }

            return state;
        }
    }
}
