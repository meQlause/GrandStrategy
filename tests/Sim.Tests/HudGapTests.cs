using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class HudGapTests
    {
        private static readonly string[] Months =
        {
            "Jan",
            "Feb",
            "Mar",
            "Apr",
            "Mei",
            "Jun",
            "Jul",
            "Agu",
            "Sep",
            "Okt",
            "Nov",
            "Des",
        };

        [Test]
        public void OutputTopicRowsSumToTheMonthlyOutputReading()
        {
            Simulation sim = Started(8);
            CauseReport report = sim.Explain("ardenia", "output");
            Assert.That(report.Value, Is.GreaterThan(0.0));
            Assert.That(report.Value, Is.EqualTo(sim.Player.Hud.Value(HudMetricIds.Output)).Within(1e-9));
            Assert.That(report.Factors.Sum(item => item.Impact), Is.EqualTo(report.Value).Within(report.Value * 1e-9));
        }

        [Test]
        public void OutputTopicListsSectorRowsFromRecipeData()
        {
            CauseReport report = Started(8).Explain("ardenia", "output");
            var sectors = report
                .Factors.Where(item => item.Label.StartsWith("sektor ", System.StringComparison.Ordinal))
                .ToList();
            Assert.That(sectors, Is.Not.Empty);
            Assert.That(sectors.All(item => item.Impact > 0.0), Is.True);
            Assert.That(sectors.Select(item => item.Label).Distinct().Count(), Is.EqualTo(sectors.Count));
        }

        [Test]
        public void CapitalTopicRowsSumToThePoliticalCapitalAfterSpending()
        {
            Simulation sim = Started(8);
            var change = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 4 };
            sim.Player.ApplyPolicy("ardenia", change);
            sim.RunWeeks(60);
            CauseReport report = sim.Explain("ardenia", "modal_politik");
            Assert.That(report.Value, Is.EqualTo(sim.Player.Hud.Value(HudMetricIds.Capital)).Within(1e-9));
            Assert.That(report.Factors.Sum(item => item.Impact), Is.EqualTo(report.Value).Within(1e-9));
            Assert.That(report.Factors.Any(item => item.Label == CapitalReasons.Accrual && item.Impact > 0.0));
        }

        [Test]
        public void RankingTopicRowsSumToTheScoreAndTheHudCarriesTheRank()
        {
            Simulation sim = Started(60);
            CauseReport report = sim.Explain("ardenia", "peringkat");
            PowerRanking ranking = sim.LatestRankings["ardenia"];
            Assert.That(report.Value, Is.EqualTo(ranking.Score).Within(1e-9));
            Assert.That(report.Factors.Sum(item => item.Impact), Is.EqualTo(report.Value).Within(1e-9));
            Assert.That(sim.Player.Hud.Value(HudMetricIds.Rank), Is.EqualTo(ranking.Rank));
        }

        [Test]
        public void DirectionIsRecordedMonthlyFromTheSocietyReading()
        {
            Simulation sim = Started(8);
            Assert.That(sim.Player.Hud.Series(HudMetricIds.Direction).Count, Is.EqualTo(2));
            Assert.That(sim.Player.Hud.Value(HudMetricIds.Direction), Is.InRange(0.0, 1.0));
        }

        [Test]
        public void ProjectionCarriesOutputAndBudgetForBothBranches()
        {
            Simulation sim = Started(8);
            var change = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 4 };
            PolicyProjection projection = sim.Player.Hud.Project(change)!;
            foreach (string metric in new[] { HudMetricIds.Output, HudMetricIds.Budget })
            {
                Assert.That(projection.Baseline.ContainsKey(metric), Is.True);
                Assert.That(projection.Changed.ContainsKey(metric), Is.True);
            }

            Assert.That(projection.Baseline[HudMetricIds.Output], Is.GreaterThan(0.0));
            double moved = projection.Changed[HudMetricIds.Budget];
            Assert.That(moved, Is.Not.EqualTo(projection.Baseline[HudMetricIds.Budget]));
        }

        [Test]
        public void CalendarMapsWeekOfYearToIndonesianMonthAndYear()
        {
            const string pattern = "Minggu {0} · {1} {2}";
            Assert.That(CalendarText.Format(pattern, Months, 10), Is.EqualTo("Minggu 11 · Mar 2000"));
            Assert.That(CalendarText.Format(pattern, Months, 51), Is.EqualTo("Minggu 52 · Des 2000"));
            Assert.That(CalendarText.Format(pattern, Months, 52), Is.EqualTo("Minggu 1 · Jan 2001"));
        }

        [Test]
        public void CalendarCoversEveryMonthInOrderAcrossTheYear()
        {
            var seen = Enumerable
                .Range(0, TickScheduler.WeeksPerYear)
                .Select(week => TickScheduler.MonthOfYear(week))
                .ToList();
            Assert.That(seen, Is.Ordered);
            Assert.That(seen.Distinct().Count(), Is.EqualTo(TickScheduler.MonthsPerYear));
        }

        private static Simulation Started(int weeks)
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 9);
            sim.SetPlayerCountry("ardenia");
            sim.RunWeeks(weeks);
            return sim;
        }
    }
}
