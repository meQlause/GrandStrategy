using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Events;
using GS.Sim;
using GS.Society;
using NUnit.Framework;
using Sources = System.Func<string, GS.Actors.IDecisionSource?>;
using Years = System.Collections.Generic.List<GS.Sim.YearSnapshotEventArgs>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class EventWiringTests
    {
        private const string Stability = "stabilitas";
        private const int Cooldown = 100000;

        [Test]
        public void ShippedCatalogueReadsEveryMetricFromRealState()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            var simulation = new Simulation(content, 1, null, EventLoader.Load(directory, content));
            Assert.DoesNotThrow(() => simulation.RunWeeks(52 * 5));
        }

        [Test]
        public void BlockadeEventReadsPressureFromTheActualFront()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            ModelSet models = Models(content);
            var state = new EventState(models, new EventReach(models), catalog.Tuning);
            EventTrigger trigger = catalog.Get("konvoi_diblokade").Trigger;
            const string target = "cyrenex";
            Assert.That(trigger.Holds(state, target), Is.False);
            Front front = models.War.Book.Open("bumira", target, TickScheduler.StartYear);
            StockLedger ledger = models.ById[target].Ledger;
            string fuel = models.War.Rules.Stocks.FuelId;
            ledger.Remove(fuel, ledger.Get(fuel));
            Assert.That(state.Read(target, EventKeys.BlockadePressure), Is.Positive);
            Assert.That(trigger.Holds(state, target), Is.True);
            models.War.Book.Close(front);
            Assert.That(trigger.Holds(state, target), Is.False);
        }

        [Test]
        public void ResearchEventRequiresANewTierDuringTheCurrentMonth()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            ModelSet models = Models(content);
            var state = new EventState(models, new EventReach(models), catalog.Tuning);
            Country country = content.Countries[0];
            string id = country.CountryId;
            var research = new ResearchStep(content.Research!, new[] { id }, 1);
            state.Begin(research);
            EventTrigger trigger = catalog.Get("terobosan_riset").Trigger;
            Assert.That(trigger.Holds(state, id), Is.False);

            country.Ledger.Add("pendidikan", 5000.0);
            for (int month = 0; month < 24 && !trigger.Holds(state, id); month++)
            {
                research.Month(new[] { country });
            }

            Assert.That(trigger.Holds(state, id), Is.True);
            research.Month(System.Array.Empty<Country>());
            Assert.That(trigger.Holds(state, id), Is.False);
        }

        [Test]
        public void AMetricWithoutASimSourceIsRejected()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            EventCatalog catalog = EventFixtures.Catalog("no_such_metric", 1.0, Cooldown);
            Assert.Throws<InvalidDataException>(() => new Simulation(content, 1, null, catalog));
        }

        [Test]
        public void TheChosenOptionIsRecordedAndItsStockChangeApplied()
        {
            Years played = Run(1, EventFixtures.Catalog(Stability, 1.0, Cooldown), 1, First);
            CountrySnapshot country = played[1].Countries[0];
            Assert.That(country.GameEvents, Has.Count.EqualTo(1));
            Assert.That(country.GameEvents[0].ChoiceName, Is.EqualTo("Boost"));
            double boosted = Pangan(EventFixtures.Catalog(Stability, 1.0, Cooldown), 2);
            Assert.That(Pangan(null, 2), Is.LessThan(boosted - 100000.0));
        }

        [Test]
        public void ACooldownKeepsTheEventFromRepeating()
        {
            Years played = Run(1, EventFixtures.Catalog(Stability, 1.0, Cooldown), 5, First);
            Assert.That(played.SelectMany(year => year.Countries).Sum(item => item.GameEvents.Count), Is.EqualTo(3));
        }

        [Test]
        public void AnEventModifierLapsesWhenItsDurationEnds()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 1, First, EventFixtures.Catalog(Stability, 1.0, Cooldown));
            simulation.RunWeeks(3);
            Country country = simulation.Countries[0];
            double active = country.Modifiers.Resolve("pabrik", 100.0);
            simulation.RunWeeks(20);
            Assert.That(country.Modifiers.Resolve("pabrik", 100.0), Is.GreaterThan(active * 1.5));
        }

        [Test]
        public void TheSameSeedFiresTheSameEvents()
        {
            EventCatalog catalog = EventFixtures.Catalog(Stability, 0.2, 20);
            Assert.That(Trace(Run(7, catalog, 12)), Is.EqualTo(Trace(Run(7, catalog, 12))));
            Assert.That(Trace(Run(7, catalog, 12)), Is.Not.Empty);
        }

        [Test]
        public void EventDeskNeverIgnoresAnEventWithChoicesEvenWhenEveryChoiceHurts()
        {
            EventCatalog catalog = EventFixtures.CostlyCatalog(Stability, 1.0, Cooldown);
            Years played = Run(1, catalog, 1);
            List<EventRecord> records = played[1].Countries[0].GameEvents.ToList();
            Assert.That(records, Is.Not.Empty);
            Assert.That(records.All(item => !item.IsIgnored), Is.True);
            Assert.That(records.All(item => item.ChoiceName == "Ringan"), Is.True);
        }

        private static double Pangan(EventCatalog? catalog, int weeks)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 1, First, catalog);
            simulation.RunWeeks(weeks);
            return simulation.Countries[0].Ledger.Get("pangan");
        }

        private static ModelSet Models(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }

        private static List<string> Trace(IEnumerable<YearSnapshotEventArgs> years)
        {
            var lines = new List<string>();
            foreach (YearSnapshotEventArgs year in years)
            {
                var records = year.Countries.SelectMany(item => item.GameEvents);
                lines.AddRange(records.Select(item => year.Year + item.CountryId + item.ChoiceName));
            }

            return lines;
        }

        private static IDecisionSource? First(string countryId)
        {
            return new FirstMoveSource();
        }

        private static Years Run(long seed, EventCatalog? catalog, int years, Sources? sources = null)
        {
            var snapshots = new Years();
            var simulation = new Simulation(ContentLoader.Load(DataDirectory.Find()), seed, sources, catalog);
            simulation.YearCompleted += (sender, snapshot) => snapshots.Add(snapshot);
            simulation.Run(years);
            return snapshots;
        }
    }
}
