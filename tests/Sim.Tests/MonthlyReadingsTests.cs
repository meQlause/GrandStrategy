using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class MonthlyReadingsTests
    {
        private const double Tolerance = 1e-9;

        [Test]
        public void OutputAndBudgetAreReadFromTheFirstMonth()
        {
            Simulation sim = Started(1);
            HudDesk hud = sim.Player.Hud;
            Assert.That(hud.Value(HudMetricIds.Output), Is.GreaterThan(0.0));
            Assert.That(hud.Series(HudMetricIds.Output), Has.Count.EqualTo(1));
            Assert.That(hud.Series(HudMetricIds.Budget)[0], Is.Not.EqualTo(0.0));
        }

        [Test]
        public void FirstMonthSatisfactionIsAlreadyInTheNormalRange()
        {
            IReadOnlyList<double> series = Started(1).Player.Hud.Series(HudMetricIds.Satisfaction);
            Assert.That(series[0], Is.InRange(0.3, 1.0));
        }

        [Test]
        public void SeriesGrowsOnePointPerMonthAndMovesInsideTheFirstYear()
        {
            Simulation sim = Started(52);
            HudDesk hud = sim.Player.Hud;
            foreach (string metric in new[] { HudMetricIds.Stability, HudMetricIds.Satisfaction, HudMetricIds.Output })
            {
                IReadOnlyList<double> series = hud.Series(metric);
                Assert.That(series, Has.Count.EqualTo(TickScheduler.MonthsPerYear), metric);
                Assert.That(series.Distinct().Count(), Is.GreaterThan(1), metric);
            }
        }

        [Test]
        public void TrendOverTwelveMonthsReportsDeltaAgainstThePreviousMonth()
        {
            Simulation sim = Started(52);
            IReadOnlyList<double> series = sim.Player.Hud.Series(HudMetricIds.Output);
            HudTrend trend = HudTrend.From(series, 1);
            Assert.That(trend.Samples, Has.Count.EqualTo(2));
            Assert.That(trend.Delta, Is.EqualTo(series[series.Count - 1] - series[series.Count - 2]).Within(Tolerance));
        }

        [Test]
        public void MonthlyOutputAtTheLastMonthEqualsTheClosedYearBook()
        {
            Simulation sim = Started(51);
            double beforeClose = sim.Player.Hud.Value(HudMetricIds.Output);
            sim.RunWeeks(1);
            Assert.That(sim.Player.Hud.Value(HudMetricIds.Output), Is.EqualTo(beforeClose).Within(Tolerance));
        }

        [Test]
        public void MonthlyProjectionIsDeterministicAndLeavesTheLiveGameUntouched()
        {
            var changes = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 4 };
            Simulation probed = Started(30);
            PolicyProjection first = probed.Player.Hud.Project(changes)!;
            PolicyProjection second = probed.Player.Hud.Project(changes)!;
            Simulation control = Started(30);
            Assert.That(first.HorizonMonths, Is.EqualTo(TickScheduler.MonthsPerYear));
            foreach (string key in first.Changed.Keys)
            {
                Assert.That(second.Changed[key], Is.EqualTo(first.Changed[key]).Within(Tolerance));
                Assert.That(second.Baseline[key], Is.EqualTo(first.Baseline[key]).Within(Tolerance));
            }

            Assert.That(Output(probed), Is.EqualTo(Output(control)));
            probed.RunWeeks(60);
            control.RunWeeks(60);
            Assert.That(Output(probed), Is.EqualTo(Output(control)));
        }

        [Test]
        public void StabilityRowsSumToTheMonthlyValueEveryMonth()
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 9);
            sim.SetPlayerCountry("ardenia");
            for (int month = 0; month < 14; month++)
            {
                sim.RunWeeks(4);
                CauseReport report = sim.Explain("ardenia", "stabilitas");
                Assert.That(report.Factors.Sum(item => item.Impact), Is.EqualTo(report.Value).Within(1e-9));
                Assert.That(report.Value, Is.EqualTo(sim.Player.Hud.Value(HudMetricIds.Stability)).Within(1e-9));
            }
        }

        [Test]
        public void ReplayOfTheSameSeedGivesTheSameMonthlySeries()
        {
            IReadOnlyList<double> first = Started(40).Player.Hud.Series(HudMetricIds.Output);
            IReadOnlyList<double> second = Started(40).Player.Hud.Series(HudMetricIds.Output);
            Assert.That(second, Is.EqualTo(first));
        }

        private static double Output(Simulation sim) => sim.Player.Hud.Value(HudMetricIds.Output);

        private static Simulation Started(int weeks)
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 9);
            sim.SetPlayerCountry("ardenia");
            sim.RunWeeks(weeks);
            return sim;
        }
    }
}
