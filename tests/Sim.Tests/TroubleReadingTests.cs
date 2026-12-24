using System.Collections.Generic;
using System.Linq;
using GS.Data;
using GS.Events;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class TroubleReadingTests
    {
        private const string Metric = "stabilitas";
        private const string Player = "bumira";
        private const long Cooldown = 100000;

        private static readonly string[] Stocks = { "pangan", "energi", "modal", "barang_industri", "pasukan" };

        [Test]
        public void ACrisisIsReadWhileItWaitsAndUntilItsAftermathEnds()
        {
            Simulation simulation = Build();
            simulation.SetPlayerCountry(Player);
            simulation.Choices.HoldEvents(true);
            TroubleReading waiting = First(simulation);
            Assert.That(waiting.IsWaiting, Is.True);
            Assert.That(waiting.LeftAt(simulation.CurrentWeek), Is.EqualTo(1.0));
            Assert.That(waiting.Severity, Is.InRange(0.0, 1.0));
            Assert.That(waiting.CountryIds, Is.EqualTo(new[] { Player }));

            simulation.RunWeeks(20);
            TroubleReading? settled = simulation.ReadTroubles().FirstOrDefault(item => item.CountryId == Player);
            Assert.That(settled == null || !settled.IsWaiting, Is.True);
            simulation.RunWeeks(20);
            Assert.That(simulation.ReadTroubles().Any(item => item.CountryId == Player), Is.False);
        }

        [Test]
        public void ReadingTroublesNeverChangesTheWorld()
        {
            Simulation watched = Build();
            Simulation alone = Build();
            for (int week = 0; week < 60; week++)
            {
                watched.RunWeeks(1);
                alone.RunWeeks(1);
                Look(watched);
            }

            Assert.That(Print(watched), Is.EqualTo(Print(alone)));
        }

        [Test]
        public void HarsherCrisesReachMoreProvincesInAFixedOrder()
        {
            Simulation simulation = Build();
            IReadOnlyList<string> mild = simulation.PickProvinces(Player, TroublePull.People, 0.1);
            IReadOnlyList<string> harsh = simulation.PickProvinces(Player, TroublePull.People, 1.0);
            int held = simulation.Countries.First(item => item.CountryId == Player).Provinces.Count;
            Assert.That(mild, Has.Count.EqualTo(1));
            Assert.That(harsh, Has.Count.EqualTo(held));
            Assert.That(harsh.Take(1), Is.EqualTo(mild));
            Assert.That(simulation.PickProvinces(Player, TroublePull.People, 1.0), Is.EqualTo(harsh));
        }

        [Test]
        public void CoastalTroubleSkipsProvincesWithoutASea()
        {
            Simulation simulation = Build();
            HashSet<string> coastal = simulation
                .Countries.SelectMany(country => country.Provinces)
                .Where(province => province.Traits.SeaZone != null)
                .Select(province => province.ProvinceId)
                .ToHashSet();
            foreach (string countryId in simulation.Countries.Select(country => country.CountryId))
            {
                Assert.That(simulation.PickProvinces(countryId, TroublePull.Coast, 1.0), Is.SubsetOf(coastal));
            }
        }

        private static TroubleReading First(Simulation simulation)
        {
            for (int week = 0; week < 52; week++)
            {
                simulation.RunWeeks(1);
                TroubleReading? found = simulation.ReadTroubles().FirstOrDefault(item => item.CountryId == Player);
                if (found != null)
                {
                    return found;
                }
            }

            throw new AssertionException("No crisis appeared in the first year.");
        }

        private static void Look(Simulation simulation)
        {
            simulation.ReadTroubles();
            simulation.ReadUnrest();
            simulation.ReadDebtCrises();
            simulation.ReadRefugees();
            simulation.PickProvinces(Player, TroublePull.Farms, 1.0);
        }

        private static string Print(Simulation simulation)
        {
            IEnumerable<string> stocks = simulation.Countries.SelectMany(country =>
                Stocks.Select(id => country.CountryId + id + country.Ledger.Get(id).ToString("R"))
            );
            return string.Join("|", stocks);
        }

        private static Simulation Build()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            return new Simulation(content, 1, null, EventFixtures.CostlyCatalog(Metric, 5.0, Cooldown));
        }
    }
}
