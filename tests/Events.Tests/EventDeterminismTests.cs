using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Events;
using NUnit.Framework;

namespace GS.Tests.Events
{
    [TestFixture]
    public sealed class EventDeterminismTests
    {
        private static readonly string[] Ids = { "p1", "p2", "p3" };

        [Test]
        public void SameSeedGivesTheSameEvents()
        {
            List<string> first = Run(42, 0.2);
            Assert.That(first, Is.Not.Empty);
            Assert.That(Run(42, 0.2), Is.EqualTo(first));
        }

        [Test]
        public void DifferentSeedsGiveDifferentEvents()
        {
            Assert.That(Run(43, 0.2), Is.Not.EqualTo(Run(42, 0.2)));
        }

        [Test]
        public void ProceduralInstancesFillSlotsFromThePoolAndRange()
        {
            var engine = new EventEngine(TestCatalog.Make(9, TestCatalog.Procedural("quake", 1.0)), 7);
            IReadOnlyList<EventInstance> raised = engine.Spawn(Provinces(), 0);
            Assert.That(raised, Has.Count.EqualTo(3));
            foreach (EventInstance instance in raised)
            {
                Assert.That(TestCatalog.Pool, Does.Contain(instance.Draw.Label));
                Assert.That(instance.Draw.Magnitude, Is.InRange(0.5, 2.0));
            }
        }

        [Test]
        public void MagnitudeScalesTheEffectAndTheStockChange()
        {
            var engine = new EventEngine(TestCatalog.Make(9, TestCatalog.Procedural("quake", 1.0)), 7);
            EventInstance instance = engine.Spawn(Provinces(), 0)[0];
            EventResolution result = engine.Choose(instance.InstanceId, "a", 0);
            double magnitude = instance.Draw.Magnitude;
            Assert.That(result.StockChanges["money"], Is.EqualTo(-10.0 * magnitude).Within(1e-9));
            Modifier modifier = engine.ModifiersFor(instance.ScopeId, 1).Single();
            Assert.That(modifier.Multiplier, Is.EqualTo(1.0 + (0.5 * magnitude)).Within(1e-9));
        }

        [Test]
        public void ProvinceScopeRaisesPerProvinceAndKeepsEffectsLocal()
        {
            var engine = new EventEngine(TestCatalog.Make(9, TestCatalog.Event("e", EventScope.Province, 1.0, 0)), 1);
            IReadOnlyList<EventInstance> raised = engine.Spawn(Provinces(), 0);
            Assert.That(raised.Select(item => item.ScopeId), Is.EqualTo(Ids));
            engine.Choose(raised[1].InstanceId, "a", 0);
            Assert.That(engine.ModifiersFor("p2", 1), Has.Count.EqualTo(1));
            Assert.That(engine.ModifiersFor("p1", 1), Is.Empty);
        }

        [Test]
        public void PendingCapPerScopeLimitsConcurrentEvents()
        {
            EventDefinition one = TestCatalog.Event("one", EventScope.Country, 1.0, 0);
            EventDefinition two = TestCatalog.Event("two", EventScope.Country, 1.0, 0);
            EventDefinition three = TestCatalog.Event("three", EventScope.Country, 1.0, 0);
            var engine = new EventEngine(TestCatalog.Make(2, one, two, three), 1);
            var state = new FakeState().Scope(EventScope.Country, "aaa").Set("aaa", TestCatalog.Metric, 5.0);
            Assert.That(engine.Spawn(state, 0), Has.Count.EqualTo(2));
        }

        private static FakeState Provinces()
        {
            var state = new FakeState().Scope(EventScope.Province, "p1", "p2", "p3");
            foreach (string id in Ids)
            {
                state.Set(id, TestCatalog.Metric, 5.0);
            }

            return state;
        }

        private static List<string> Run(long seed, double weight)
        {
            EventDefinition definition = TestCatalog.Procedural("quake", weight);
            var engine = new EventEngine(TestCatalog.Make(5, definition), seed);
            var log = new List<string>();
            for (int tick = 0; tick < 100; tick++)
            {
                foreach (EventInstance raised in engine.Spawn(Provinces(), tick))
                {
                    log.Add(raised.InstanceId + raised.Draw.Label + raised.Draw.Magnitude);
                    engine.Choose(raised.InstanceId, "a", tick);
                }
            }

            return log;
        }
    }
}
