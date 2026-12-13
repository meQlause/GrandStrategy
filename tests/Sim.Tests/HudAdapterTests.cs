using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class HudAdapterTests
    {
        private static readonly IReadOnlyDictionary<string, string> NoLinks = new Dictionary<string, string>();
        private static readonly double[] Single = { 5.0 };
        private static readonly string[] Wanted = { "stabilitas", "kepercayaan", "kepuasan" };
        private static readonly string[] Monthly =
        {
            HudMetricIds.Stability,
            HudMetricIds.Budget,
            HudMetricIds.Capital,
        };

        private static readonly string[] Labels = { "stabilitas", "inflasi" };
        private static readonly string[] Steps = { "stabilitas", "besar" };
        private static readonly string[] Suffixes = { string.Empty, " rb", " jt" };

        [Test]
        public void TrendKeepsTheLatestWindowAndReportsTheDelta()
        {
            var series = Enumerable.Range(0, 30).Select(item => item * 2.0).ToList();
            HudTrend trend = HudTrend.From(series, 12);
            Assert.That(trend.Samples.Count, Is.EqualTo(13));
            Assert.That(trend.Latest, Is.EqualTo(58.0));
            Assert.That(trend.Delta, Is.EqualTo(24.0));
        }

        [Test]
        public void TrendOfShortOrEmptySeriesIsStillSafe()
        {
            Assert.That(HudTrend.From(Array.Empty<double>(), 12).Samples, Is.Empty);
            HudTrend single = HudTrend.From(Single, 12);
            Assert.That(single.Latest, Is.EqualTo(5.0));
            Assert.That(single.Delta, Is.EqualTo(0.0));
        }

        [Test]
        public void CauseRowsCarryImpactDetailAndLinks()
        {
            var factors = new List<CauseFactor>
            {
                new CauseFactor("stabilitas", 0.5, 0.2, "penopang"),
                new CauseFactor("inflasi", 0.1, -0.1, string.Empty),
            };
            var report = new CauseReport("aaa", "kepercayaan", 0.7, factors);
            var links = new Dictionary<string, string> { { "kepercayaan|stabilitas", "stabilitas" } };
            IReadOnlyList<CauseRow> rows = CauseRows.From(report, links);
            Assert.That(rows.Select(row => row.Label), Is.EqualTo(Labels));
            Assert.That(rows[0].LinkedTopic, Is.EqualTo("stabilitas"));
            Assert.That(rows[0].CanDrill, Is.True);
            Assert.That(rows[1].CanDrill, Is.False);
            Assert.That(rows[1].Impact, Is.EqualTo(-0.1));
        }

        [Test]
        public void ChainFollowsALinkedTopicWithTheLargestCausesFirst()
        {
            var inner = new List<CauseFactor>
            {
                new CauseFactor("kecil", 0.0, 0.01, string.Empty),
                new CauseFactor("besar", 0.0, -0.5, string.Empty),
            };
            var row = new CauseRow("stabilitas", "penopang", 0.2, "stabilitas");
            CauseReport Explain(string topic) => new CauseReport("aaa", topic, 0.0, inner);
            IReadOnlyList<CauseRow> chain = CauseChain.Build(Explain, NoLinks, row, 1);
            Assert.That(chain.Select(item => item.Label), Is.EqualTo(Steps));
        }

        [Test]
        public void FormatUsesIndonesianSeparatorsAndTrueMinus()
        {
            Assert.That(HudFormat.WithSign(-4.25, 1), Is.EqualTo("−4,3").Or.EqualTo("−4,2"));
            Assert.That(HudFormat.WithSign(2.0, 1), Is.EqualTo("+2,0"));
            Assert.That(HudFormat.WithSign(0.0, 1), Is.EqualTo("0,0"));
            Assert.That(HudFormat.Percent(0.624), Is.EqualTo("62%"));
            Assert.That(HudFormat.Compact(1840000.0, Suffixes, 1000.0), Is.EqualTo("1,84 jt"));
        }

        [Test]
        public void HudSeriesRecordsRealMetricsEveryMonthForThePlayerOnly()
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 5);
            sim.SetPlayerCountry("ardenia");
            sim.RunWeeks(6);
            HudDesk hud = sim.Player.Hud;
            foreach (string metric in Monthly)
            {
                Assert.That(hud.Series(metric).Count, Is.EqualTo(2));
            }

            IReadOnlyList<double> stability = hud.Series(HudMetricIds.Stability);
            Assert.That(stability[stability.Count - 1], Is.EqualTo(hud.Value(HudMetricIds.Stability)));
            Assert.That(hud.Value(HudMetricIds.Stability), Is.EqualTo(sim.Explain("ardenia", "stabilitas").Value));
        }

        [Test]
        public void SatisfactionTopicSumsToTheHudValue()
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 5);
            sim.SetPlayerCountry("ardenia");
            sim.RunWeeks(2);
            CauseReport report = sim.Explain("ardenia", "kepuasan");
            Assert.That(report.Factors, Is.Not.Empty);
            Assert.That(report.Factors.Sum(item => item.Impact), Is.EqualTo(report.Value).Within(1e-9));
            Assert.That(report.Value, Is.EqualTo(sim.Player.Hud.Value(HudMetricIds.Satisfaction)).Within(1e-9));
        }

        [Test]
        public void ProjectionDoesNotChangeTheLiveGameAndIsDeterministic()
        {
            var changes = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 4 };
            Simulation probed = Started();
            PolicyProjection first = probed.Player.Hud.Project(changes)!;
            PolicyProjection second = probed.Player.Hud.Project(changes)!;
            Simulation control = Started();
            probed.RunWeeks(110);
            control.RunWeeks(110);
            foreach (string key in first.Changed.Keys)
            {
                Assert.That(second.Changed[key], Is.EqualTo(first.Changed[key]).Within(1e-12));
                Assert.That(second.Baseline[key], Is.EqualTo(first.Baseline[key]).Within(1e-12));
            }

            Assert.That(first.HorizonMonths, Is.GreaterThan(0));
            foreach (string metric in Wanted)
            {
                double live = probed.Player.Hud.Value(metric);
                Assert.That(live, Is.EqualTo(control.Player.Hud.Value(metric)).Within(1e-12));
                int count = control.Player.Hud.Series(metric).Count;
                Assert.That(probed.Player.Hud.Series(metric).Count, Is.EqualTo(count));
            }
        }

        private static Simulation Started()
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 9);
            sim.SetPlayerCountry("ardenia");
            sim.RunWeeks(8);
            return sim;
        }
    }
}
