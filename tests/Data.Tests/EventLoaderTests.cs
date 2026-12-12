using System;
using System.IO;
using System.Linq;
using GS.Data;
using GS.Events;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class EventLoaderTests
    {
        private static readonly string DataPath = DataDirectory.Find();
        private static readonly string[] Durations = { "singkat", "permanen", "memudar" };

        [Test]
        public void ShippedCatalogueLoadsWithFixedAndProceduralEvents()
        {
            EventCatalog catalog = EventLoader.Load(DataPath, ContentLoader.Load(DataPath));
            Assert.That(catalog.Definitions.Count(item => item.Procedural == null), Is.InRange(10, 20));
            Assert.That(catalog.Definitions.Count(item => item.Procedural != null), Is.InRange(2, 3));
            Assert.That(catalog.Definitions.Select(item => item.Scope).Distinct().Count(), Is.EqualTo(3));
            Assert.That(catalog.Definitions.All(item => item.Choices.Count >= 2 && item.Choices.Count <= 3), Is.True);
            Assert.That(catalog.Tuning.Durations.Keys, Is.SupersetOf(Durations));
        }

        [Test]
        public void ShippedChainsPointAtExistingEvents()
        {
            EventCatalog catalog = EventLoader.Load(DataPath, ContentLoader.Load(DataPath));
            var chained = catalog.Definitions.SelectMany(item => item.Choices).Select(c => c.Outcome.FollowUp);
            Assert.That(chained.OfType<FollowUp>().Select(next => catalog.Get(next.EventId).EventId), Is.Not.Empty);
        }

        [Test]
        public void UnknownMetricIsRejected()
        {
            AssertRejects(root => root["events"]![0]!["when"]![0]!["metric"] = "tidak_ada", "unknown id");
        }

        [Test]
        public void UnknownRecipeTargetIsRejected()
        {
            AssertRejects(root => Choice(root)["effects"]![0]!["target"] = "tidak_ada", "unknown id");
        }

        [Test]
        public void UnknownStockIsRejected()
        {
            AssertRejects(root => Choice(root)["stock"] = new JObject { { "tidak_ada", 1 } }, "unknown id");
        }

        [Test]
        public void UnknownDurationIsRejected()
        {
            AssertRejects(root => Choice(root)["effects"]![0]!["duration"] = "lama_sekali", "unknown duration");
        }

        [Test]
        public void UnknownFollowUpIsRejected()
        {
            var next = new JObject { { "event", "x" }, { "delay", 1 } };
            AssertRejects(root => Choice(root)["followUp"] = next, "unknown id");
        }

        [Test]
        public void WeightOutsideZeroToOneIsRejected()
        {
            AssertRejects(root => root["events"]![0]!["weight"] = 1.5, "between 0 and 1");
        }

        [Test]
        public void OneChoiceIsRejected()
        {
            AssertRejects(root => ((JArray)root["events"]![1]!["choices"]!).RemoveAt(1), "2 or 3 choices");
        }

        [Test]
        public void DuplicateEventIdIsRejected()
        {
            AssertRejects(root => root["events"]![1]!["id"] = root["events"]![0]!["id"], "duplicate event");
        }

        [Test]
        public void InvertedProceduralRangeIsRejected()
        {
            AssertRejects(root => Procedural(root)["procedural"]!["max"] = 0.1, "min <= max");
        }

        private static JToken Choice(JObject root)
        {
            return root["events"]![0]!["choices"]![0]!;
        }

        private static JToken Procedural(JObject root)
        {
            return root["events"]!.First(item => item["procedural"] != null);
        }

        private static void AssertRejects(Action<JObject> damage, string message)
        {
            JObject root = JObject.Parse(File.ReadAllText(Path.Combine(DataPath, "events.json")));
            damage(root);
            string temp = Path.Combine(Path.GetTempPath(), "gs_events_" + Path.GetRandomFileName());
            System.IO.Directory.CreateDirectory(temp);
            File.WriteAllText(Path.Combine(temp, "events.json"), root.ToString());
            try
            {
                ContentSet content = ContentLoader.Load(DataPath);
                var error = Assert.Throws<InvalidDataException>(() => EventLoader.Load(temp, content));
                Assert.That(error!.Message, Does.Contain(message));
            }
            finally
            {
                System.IO.Directory.Delete(temp, true);
            }
        }
    }
}
