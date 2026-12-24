using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class CardReadingTests
    {
        private const double Tolerance = 1e-9;
        private const string Player = "ardenia";

        [Test]
        public void ProvincePeopleAddUpToTheCountryPopulation()
        {
            Simulation sim = Started(60);
            foreach (string id in sim.Countries.Select(country => country.CountryId))
            {
                double people = Provinces(sim, id).Sum(card => card.People);
                Assert.That(people, Is.EqualTo(sim.ReadNationCard(id)!.People).Within(1e-6), id);
            }
        }

        [Test]
        public void ProvinceSharesOfNationalProductionStayBetweenZeroAndOne()
        {
            Simulation sim = Started(60);
            foreach (ProvinceCard card in Provinces(sim, Player))
            {
                Assert.That(card.Production.Values.Min(), Is.GreaterThanOrEqualTo(0.0), card.ProvinceId);
                Assert.That(card.Production.Values.Max(), Is.LessThanOrEqualTo(1.0 + Tolerance), card.ProvinceId);
            }
        }

        [Test]
        public void EveryFocusOptionCanBeOrderedAndIsReadBack()
        {
            Simulation sim = Started(1);
            string province = sim.ProvincesOf(Player)[0];
            Assert.That(sim.ReadFocusOptions().Count, Is.GreaterThan(0));
            foreach (FocusOption option in sim.ReadFocusOptions())
            {
                Assert.That(sim.SetProvinceFocus(Player, province, option.FocusId), Is.True, option.FocusId);
                Assert.That(sim.ReadProvinceCard(province)!.FocusId, Is.EqualTo(option.FocusId));
            }
        }

        [Test]
        public void AHealthyCountryShowsNoSignOfCollapse()
        {
            CollapseReading reading = Started(60).ReadCollapse(Player);
            Assert.That(reading.Stage, Is.EqualTo(CollapseStage.Calm));
            Assert.That(reading.HasFallen, Is.False);
        }

        [Test]
        public void GroupSizesAndPowerAreShares()
        {
            NationCard card = Started(60).ReadNationCard(Player)!;
            Assert.That(card.Groups.Count, Is.GreaterThan(0));
            Assert.That(card.Groups.Sum(group => group.Size), Is.EqualTo(1.0).Within(1e-6));
            Assert.That(card.Groups.Sum(group => group.Power), Is.EqualTo(1.0).Within(1e-6));
        }

        [Test]
        public void UnknownIdsReadAsNothing()
        {
            Simulation sim = Started(1);
            Assert.That(sim.ReadNationCard("tidak_ada"), Is.Null);
            Assert.That(sim.ReadProvinceCard("tidak_ada"), Is.Null);
        }

        [Test]
        public void ReadingEveryCardEachWeekDoesNotChangeTheSimulation()
        {
            Assert.That(Trace(true), Is.EqualTo(Trace(false)));
        }

        private static List<double> Trace(bool isRead)
        {
            Simulation sim = Started(0);
            for (int week = 0; week < 2 * TickScheduler.WeeksPerYear; week++)
            {
                sim.RunWeeks(1);
                if (isRead)
                {
                    ReadAll(sim);
                }
            }

            return sim
                .Countries.SelectMany(country => sim.Stocks.Select(stock => country.Ledger.Get(stock.StockId)))
                .ToList();
        }

        private static void ReadAll(Simulation sim)
        {
            foreach (string id in sim.Countries.Select(country => country.CountryId))
            {
                sim.ReadNationCard(id);
                Assert.That(Provinces(sim, id), Is.Not.Null);
            }
        }

        private static List<ProvinceCard> Provinces(Simulation sim, string countryId) =>
            sim.ProvincesOf(countryId).Select(id => sim.ReadProvinceCard(id)!).ToList();

        private static Simulation Started(int weeks)
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 9);
            sim.SetPlayerCountry(Player);
            sim.RunWeeks(weeks);
            return sim;
        }
    }
}
