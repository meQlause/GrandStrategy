using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class SimulationTests
    {
        [Test]
        public void PublishesInitialAndEveryYear()
        {
            List<YearSnapshotEventArgs> snapshots = Run(1, 10);
            Assert.That(snapshots, Has.Count.EqualTo(11));
            Assert.That(snapshots[0].Year, Is.EqualTo(2000));
            Assert.That(snapshots[10].Year, Is.EqualTo(2010));
            Assert.That(snapshots[10].Countries, Has.Count.EqualTo(3));
        }

        [Test]
        public void SameSeedIsIdentical()
        {
            Assert.That(Flatten(Run(5, 40)), Is.EqualTo(Flatten(Run(5, 40))));
        }

        [Test]
        public void DifferentSeedDiffers()
        {
            Assert.That(Flatten(Run(5, 40)), Is.Not.EqualTo(Flatten(Run(6, 40))));
        }

        [Test]
        public void FiveHundredYearsStayFiniteAndNonNegative()
        {
            List<YearSnapshotEventArgs> snapshots = Run(2, 500);
            Assert.That(snapshots[snapshots.Count - 1].Year, Is.EqualTo(2500));
            Assert.That(Flatten(snapshots), Has.All.Matches<double>(value => value >= 0.0 && double.IsFinite(value)));
        }

        [Test]
        public void UnemploymentIsAShareAndPopulationStaysAlive()
        {
            foreach (CountrySnapshot country in Run(3, 500).SelectMany(year => year.Countries))
            {
                Assert.That(country.Society.Unemployment, Is.InRange(0.0, 1.0));
                Assert.That(country.Stocks["pekerja"] > 0.0 || country.War.Territory == 0.0, Is.True);
            }
        }

        [Test]
        public void StabilityAndSatisfactionStayInUnitRangeAndCoverageIsRecorded()
        {
            List<YearSnapshotEventArgs> snapshots = Run(4, 200);
            foreach (SocietyReading society in snapshots.SelectMany(year => year.Countries).Select(c => c.Society))
            {
                Assert.That(society.Stability, Is.InRange(0.0, 1.0));
                Assert.That(society.Satisfaction.Values, Has.All.InRange(0.0, 1.0));
            }

            SocietyReading last = snapshots[snapshots.Count - 1].Countries[0].Society;
            Assert.That(last.Levels["energi"], Is.GreaterThan(0.0));
            Assert.That(last.Levels[SocietyKeys.LivingStandard], Is.GreaterThan(0.0));
            Assert.That(last.Trace, Is.Not.Empty);
        }

        [Test]
        public void FiscalReadingsStayFiniteAndTrustStaysInUnitRange()
        {
            foreach (CountrySnapshot country in Run(1, 500).SelectMany(year => year.Countries))
            {
                FinanceReading finance = country.Finance;
                Assert.That(finance.Trust, Is.InRange(0.0, 1.0));
                Assert.That(finance.Debt, Is.GreaterThanOrEqualTo(0.0));
                Assert.That(double.IsFinite(finance.Deficit) && double.IsFinite(finance.DebtToOutput), Is.True);
                Assert.That(finance.Spending.Values, Has.All.GreaterThanOrEqualTo(0.0));
            }
        }

        [Test]
        public void GovernmentsCollectAndSpendFromTheFirstYear()
        {
            CountrySnapshot first = Run(1, 2)[2].Countries[0];
            Assert.That(first.Finance.Revenue, Is.GreaterThan(0.0));
            Assert.That(first.Finance.Spending["kesejahteraan"], Is.GreaterThan(0.0));
        }

        [Test]
        public void UnemploymentChangesOverTimeBecauseCapacityFollowsCapital()
        {
            List<YearSnapshotEventArgs> snapshots = Run(1, 30);
            var series = snapshots.Select(year => year.Countries[1].Society.Unemployment).Distinct().ToList();
            Assert.That(series.Count, Is.GreaterThan(10));
        }

        private static List<YearSnapshotEventArgs> Run(long seed, int years)
        {
            var snapshots = new List<YearSnapshotEventArgs>();
            var simulation = new Simulation(ContentLoader.Load(DataDirectory.Find()), seed);
            simulation.YearCompleted += (sender, snapshot) => snapshots.Add(snapshot);
            simulation.Run(years);
            return snapshots;
        }

        private static IEnumerable<double> Values(CountrySnapshot country)
        {
            SocietyReading society = country.Society;
            return country
                .Stocks.Values.Append(society.Unemployment)
                .Append(society.Stability)
                .Append(society.Emigrants)
                .Concat(country.PerCapita.Values)
                .Concat(society.Satisfaction.Values)
                .Concat(society.Levels.Values);
        }

        private static List<double> Flatten(IEnumerable<YearSnapshotEventArgs> snapshots)
        {
            return snapshots.SelectMany(year => year.Countries).SelectMany(Values).ToList();
        }
    }
}
