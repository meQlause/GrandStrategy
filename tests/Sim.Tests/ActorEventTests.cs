using System;
using System.Collections.Generic;
using System.Linq;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ActorEventTests
    {
        [Test]
        public void EveryEventCarriesTheYearAndCountryOfItsSnapshot()
        {
            foreach (YearSnapshotEventArgs year in Run(1, 40))
            {
                foreach (CountrySnapshot country in year.Countries)
                {
                    Assert.That(country.Actors.Events.All(item => item.Year == year.Year), Is.True);
                    Assert.That(country.Actors.Events.All(item => item.CountryId == country.CountryId), Is.True);
                }
            }
        }

        [Test]
        public void ARotationReportsTheAgendaResultThenTheNewLeaderWithItsTraits()
        {
            List<ActorEvent> events = Events(Run(1, 40));
            ActorEvent started = events.First(item => item.Kind == ActorEventKind.LeaderStarted);
            Assert.That(started.Traits, Is.Not.Empty);
            Assert.That(started.Subject, Is.Not.Empty);
            List<ActorEventKind> kinds = events.Select(item => item.Kind).ToList();
            bool hasResult = kinds.Contains(ActorEventKind.AgendaMet) || kinds.Contains(ActorEventKind.AgendaMissed);
            Assert.That(hasResult, Is.True);
        }

        [Test]
        public void AdoptedPolicyEventsNameTheLeverItsDirectionCostAndReasons()
        {
            List<ActorEvent> adopted = Events(Run(1, 60))
                .Where(item => item.Kind == ActorEventKind.PolicyAdopted)
                .ToList();
            Assert.That(adopted, Is.Not.Empty);
            Assert.That(adopted.All(item => item.Subject.Length > 0 && item.Reasons.Count > 0), Is.True);
            Assert.That(adopted.All(item => Math.Abs(item.Direction) > 0.5), Is.True);
            Assert.That(adopted.All(item => item.Amount > 0.0 && item.DelayMonths >= 0), Is.True);
        }

        [Test]
        public void PoliticalCapitalIsNotParkedAtItsCapForMostOfTheTimeWhereChangeIsWanted()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            double cap = content.World.Politics.Actors.Capital.Cap;
            List<YearSnapshotEventArgs> years = Run(content, 2, 100);
            foreach (string id in new[] { "ardenia", "bumira" })
            {
                var active = years.SelectMany(year => year.Countries).Where(item => item.CountryId == id).ToList();
                Assert.That(active, Is.Not.Empty, id);
                double full = active.Count(item => item.Actors.Capital >= cap - 1e-6);
                Assert.That(full / active.Count, Is.LessThan(0.5), id);
            }
        }

        [Test]
        public void WorldPopulationDoesNotExplodeBeyondFiveTimesInThreeCenturies()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            string stock = content.World.Population.PopulationStockId;
            double start = content.Countries.Sum(country => country.Ledger.Get(stock));
            var simulation = new Simulation(content, 3);
            simulation.Run(300);
            double end = simulation.Countries.Sum(country => country.Ledger.Get(stock));
            Assert.That(end, Is.LessThan(5.0 * start));
        }

        private static List<ActorEvent> Events(IEnumerable<YearSnapshotEventArgs> years)
        {
            return years.SelectMany(year => year.Countries).SelectMany(country => country.Actors.Events).ToList();
        }

        private static List<YearSnapshotEventArgs> Run(long seed, int years)
        {
            return Run(ContentLoader.Load(DataDirectory.Find()), seed, years);
        }

        private static List<YearSnapshotEventArgs> Run(ContentSet content, long seed, int years)
        {
            var snapshots = new List<YearSnapshotEventArgs>();
            var simulation = new Simulation(content, seed);
            simulation.YearCompleted += (sender, snapshot) => snapshots.Add(snapshot);
            simulation.Run(years);
            return snapshots;
        }
    }
}
