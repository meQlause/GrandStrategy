using System.Collections.Generic;
using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class MigrationRulesTests
    {
        private static readonly double[] Wanted = { 60.0, 40.0 };

        [Test]
        public void PushSeverityRisesAsLivingStandardAndStabilityFall()
        {
            MigrationPush push = Push();
            double poor = push.Severity(Levels(0.1, 0.2, 1.0));
            double rich = push.Severity(Levels(2.0, 0.7, 1.0));
            Assert.That(poor, Is.GreaterThan(0.8));
            Assert.That(rich, Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void ACrisisMultipliesTheOutflowRateButNeverPastEverybody()
        {
            MigrationPush push = Push();
            Dictionary<string, double> levels = Levels(0.1, 0.2, 1.0);
            Assert.That(push.Rate(levels, true), Is.EqualTo(3.0 * push.Rate(levels, false)).Within(1e-9));
            Assert.That(new MigrationPush(push.Factors, 0.9, 5.0).Rate(levels, true), Is.EqualTo(1.0));
        }

        [Test]
        public void PullPrefersTheBetterOffNearbyFriendlyDestinationAndNamesTheDrivingTerm()
        {
            MigrationPull pull = Pull();
            Dictionary<string, double> poor = Levels(0.2, 0.5, 1.0);
            Dictionary<string, double> rich = Levels(2.0, 0.7, 1.0);
            MigrationAppeal richNeighbour = pull.Appeal(poor, rich, new MigrationTie(0.0, 0.05));
            MigrationAppeal richOverseas = pull.Appeal(poor, rich, new MigrationTie(0.0, 0.25));
            Assert.That(richNeighbour.Total, Is.GreaterThan(richOverseas.Total));
            Assert.That(richNeighbour.Cause, Is.EqualTo(SocietyKeys.LivingStandard));
        }

        [Test]
        public void ADestinationWorseOffThanTheOriginHasNoPositiveAppeal()
        {
            MigrationAppeal appeal = Pull()
                .Appeal(Levels(2.0, 0.7, 1.0), Levels(0.2, 0.4, 1.0), new MigrationTie(0.0, 0.05));
            Assert.That(appeal.Total, Is.LessThan(0.0));
        }

        [Test]
        public void GoodRelationsRaiseTheAppealAndBadOnesLowerIt()
        {
            MigrationPull pull = Pull();
            Dictionary<string, double> home = Levels(0.5, 0.5, 1.0);
            double warm = pull.Appeal(home, home, new MigrationTie(0.8, 0.05)).Total;
            double cold = pull.Appeal(home, home, new MigrationTie(-0.8, 0.05)).Total;
            Assert.That(warm, Is.GreaterThan(cold));
        }

        [Test]
        public void IntegrationFallsWithTheShareOfRecentArrivalsAndIsZeroAtTheTolerance()
        {
            var stocks = new MigrationStocks("pendatang", "pendidikan", 1.0, 0.05);
            Assert.That(stocks.Integration(0.0, 1000.0), Is.EqualTo(1.0));
            Assert.That(stocks.Integration(25.0, 1000.0), Is.EqualTo(0.5).Within(1e-9));
            Assert.That(stocks.Integration(500.0, 1000.0), Is.EqualTo(0.0));
        }

        [Test]
        public void ALevelsRoomIsItsCapShareOfThePopulationAndTheTableClampsItsIndex()
        {
            var rows = new[] { new MigrationLevel("tutup", 0.0, 0.0), new MigrationLevel("buka", 0.01, 0.0) };
            var table = new MigrationTable(rows, 0.1);
            Assert.That(table.Level(1).Room(2000.0), Is.EqualTo(20.0).Within(1e-9));
            Assert.That(table.Level(9).Name, Is.EqualTo("buka"));
            Assert.That(table.Level(-3).Name, Is.EqualTo("tutup"));
        }

        [Test]
        public void ANarrowCapAcceptsOnlyWhatFitsAndAZeroCapRejectsEveryone()
        {
            var demands = new[] { new MigrationDemand(60.0, 0.0), new MigrationDemand(40.0, 0.0) };
            Assert.That(MigrationAllocator.Accept(demands, 50.0, 0.0).Sum(), Is.EqualTo(50.0).Within(1e-9));
            Assert.That(MigrationAllocator.Accept(demands, 0.0, 0.0).Sum(), Is.EqualTo(0.0));
            Assert.That(MigrationAllocator.Accept(demands, 500.0, 0.0), Is.EqualTo(Wanted));
        }

        [Test]
        public void SelectivityFavoursTheMoreEducatedOriginWhenTheCapBinds()
        {
            var demands = new[] { new MigrationDemand(50.0, 0.1), new MigrationDemand(50.0, 0.9) };
            IReadOnlyList<double> neutral = MigrationAllocator.Accept(demands, 40.0, 0.0);
            IReadOnlyList<double> picky = MigrationAllocator.Accept(demands, 40.0, 3.0);
            Assert.That(neutral[1], Is.EqualTo(neutral[0]).Within(1e-9));
            Assert.That(picky[1], Is.GreaterThan(picky[0]));
        }

        private static MigrationPush Push()
        {
            var factors = new List<PushFactor>
            {
                new PushFactor(SocietyKeys.LivingStandard, new GradedBand(0.8, 0.1), 1.0),
                new PushFactor(SocietyKeys.Stability, new GradedBand(0.5, 0.15), 1.0),
            };
            return new MigrationPush(factors, 0.04, 3.0);
        }

        private static MigrationPull Pull()
        {
            var weights = new Dictionary<string, double>
            {
                { SocietyKeys.LivingStandard, 1.0 },
                { SocietyKeys.Stability, 1.0 },
                { ActorKeys.Relation, 0.5 },
                { MigrationKeys.Distance, 2.0 },
            };
            return new MigrationPull(weights);
        }

        private static Dictionary<string, double> Levels(double standard, double stability, double jobs)
        {
            return new Dictionary<string, double>
            {
                { SocietyKeys.LivingStandard, standard },
                { SocietyKeys.Stability, stability },
                { SocietyKeys.Jobs, jobs },
            };
        }
    }
}
