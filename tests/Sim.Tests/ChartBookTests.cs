using System.Linq;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Sim.Tests
{
    [TestFixture]
    public sealed class ChartBookTests
    {
        private const string Home = "ardenia";

        [Test]
        public void EveryClosedYearAddsOnePointPerMetric()
        {
            Simulation sim = Run(3);
            var years = sim.Chart(Home, ChartKeys.Stability).Select(point => point.Time).ToList();
            Assert.That(years, Is.EqualTo(new long[] { 2000, 2001, 2002, 2003 }));
            Assert.That(sim.Chart(ChartKeys.World, ChartKeys.Temperature).Count, Is.EqualTo(4));
        }

        [Test]
        public void FlowMetricsStartAfterTheFirstYearCloses()
        {
            Simulation sim = Run(3);
            Assert.That(sim.Chart(Home, ChartKeys.Output).Count, Is.EqualTo(3));
            Assert.That(sim.Chart(Home, ChartKeys.Output)[0].Value, Is.GreaterThan(0.0));
        }

        [Test]
        public void TheSameSeedGivesTheSameSeries()
        {
            var first = Run(2).Chart(Home, ChartKeys.Trust).Select(point => point.Value);
            var second = Run(2).Chart(Home, ChartKeys.Trust).Select(point => point.Value);
            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void ReadingsForTheWindowsStayInRange()
        {
            Simulation sim = Run(1);
            Assert.That(sim.CrisisTrust, Is.InRange(0.0, 1.0));
            Assert.That(sim.SafeDebtRatio, Is.GreaterThan(0.0));
            Assert.That(sim.FinanceNow(Home).Output, Is.GreaterThan(0.0));
            Assert.That(sim.EmissionsOf(Home), Is.GreaterThanOrEqualTo(0.0));
            Assert.That(sim.NeighborsOf(Home), Does.Not.Contain(Home));
            string target = sim.Countries.Select(country => country.CountryId).First(id => id != Home);
            foreach (var operation in sim.EspionageOperations)
            {
                var odds = sim.EspionageOdds(Home, target, operation.OperationId);
                Assert.That(odds!.SuccessChance, Is.InRange(0.0, 1.0));
            }
        }

        private static Simulation Run(int years)
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 9);
            sim.SetPlayerCountry(Home);
            sim.RunWeeks(1);
            sim.Run(years);
            return sim;
        }
    }
}
