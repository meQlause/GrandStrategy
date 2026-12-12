using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;
using PairList = System.Collections.Generic.List<(string CountryId, GS.Sim.PowerRanking Ranking)>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class PowerRankingTests
    {
        private static readonly int[] ExpectedRanks = { 1, 2, 3 };

        [Test]
        public void ClassifiesAllFourTiersFromRules()
        {
            RankingRules rules = ContentLoader.Load(DataDirectory.Find()).Rankings!;
            Assert.That(rules.Classify(0.85, 0.4), Is.EqualTo(RankingKeys.Superpower));
            Assert.That(rules.Classify(0.65, 0.3), Is.EqualTo(RankingKeys.GreatPower));
            Assert.That(rules.Classify(0.45, 0.2), Is.EqualTo(RankingKeys.RegionalPower));
            Assert.That(rules.Classify(0.20, 0.1), Is.EqualTo(RankingKeys.MinorPower));
        }

        [Test]
        public void CategoryReferenceKeepsAWeakSoloCountryBelowMaximum()
        {
            double soloOutput = PowerRanker.NormalizeCategory(19370.0, 19370.0, 40000.0);
            double strongOutput = PowerRanker.NormalizeCategory(20000.0, 20000.0, 40000.0);

            Assert.That(soloOutput, Is.EqualTo(19370.0 / 40000.0).Within(1e-12));
            Assert.That(strongOutput, Is.EqualTo(0.5).Within(1e-12));
        }

        [Test]
        public void SimulationPopulatesAllSixCategoriesAndLegacyScores()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 1, _ => new SilentSource());
            YearSnapshotEventArgs? last = null;
            simulation.YearCompleted += (sender, snapshot) => last = snapshot;
            simulation.Run(12);

            Assert.That(last, Is.Not.Null);
            var ranks = last!.Countries.Select(item => item.Ranking.Rank).OrderBy(rank => rank);
            Assert.That(ranks, Is.EqualTo(ExpectedRanks));
            PowerRanking top = last.Countries.Single(item => item.Ranking.Rank == 1).Ranking;
            Assert.That(top.Score, Is.InRange(0.0, 1.0));
            Assert.That(top.Categories.Keys, Is.EquivalentTo(RankingKeys.Categories));
            Assert.That(top.Categories.Values, Has.All.InRange(0.0, 1.0));
            Assert.That(simulation.LegacyScores.Sum(item => item.PeakYears), Is.EqualTo(12));
        }

        [Test]
        public void DominanceTrackerRecordsQualifyingEraAndReplacementEvents()
        {
            RankingRules rules = ContentLoader.Load(DataDirectory.Find()).Rankings!;
            var tracker = new DominanceTracker(rules);
            for (int year = 2001; year <= 2012; year++)
            {
                tracker.Update(year, Pair("ardenia", 0.90, "bumira", 0.60), true);
            }

            Assert.That(tracker.DrainEvents(), Is.Empty);
            tracker.Update(2013, Pair("bumira", 0.90, "ardenia", 0.60), true);
            IReadOnlyList<string> events = tracker.DrainEvents();
            Assert.That(events, Has.Some.Contains("era adidaya: ardenia (2001-2012, 12 tahun)"));
            Assert.That(events, Has.Some.Contains("menggantikan ardenia sebagai adidaya"));
            for (int year = 2014; year <= 2024; year++)
            {
                tracker.Update(year, Pair("bumira", 0.90, "ardenia", 0.60), true);
            }

            Assert.That(tracker.Eras(), Has.Count.EqualTo(2));
            Assert.That(tracker.Eras()[0].CountryId, Is.EqualTo("ardenia"));
            Assert.That(tracker.Eras()[1].CountryId, Is.EqualTo("bumira"));
        }

        [Test]
        public void ShortDominanceBlipDoesNotEnterChronicleOrEras()
        {
            RankingRules rules = ContentLoader.Load(DataDirectory.Find()).Rankings!;
            var tracker = new DominanceTracker(rules);
            for (int year = 2001; year <= 2004; year++)
            {
                tracker.Update(year, Pair("ardenia", 0.90, "bumira", 0.60), true);
            }

            tracker.Update(2005, Pair("ardenia", 0.70, "bumira", 0.68), true);
            Assert.That(tracker.DrainEvents(), Is.Empty);
            Assert.That(tracker.Eras(), Is.Empty);
        }

        [Test]
        public void RankingsAreDeterministicAndSafeWithoutJsonFile()
        {
            var first = new Simulation(ContentLoader.Load(DataDirectory.Find()), 5);
            var second = new Simulation(ContentLoader.Load(DataDirectory.Find()), 5);
            first.Run(15);
            second.Run(15);
            Assert.That(first.LatestRankings["bumira"].Score, Is.EqualTo(second.LatestRankings["bumira"].Score));
            var firstPeaks = first.LegacyScores.Select(item => item.PeakYears);
            var secondPeaks = second.LegacyScores.Select(item => item.PeakYears);
            Assert.That(firstPeaks, Is.EqualTo(secondPeaks));
            AssertEmptyFallback();
        }

        private static void AssertEmptyFallback()
        {
            string temp = Path.Combine(Path.GetTempPath(), "gs-norank-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            try
            {
                var files = Directory
                    .GetFiles(DataDirectory.Find(), "*.json")
                    .Where(file => Path.GetFileName(file) != "rankings.json");
                foreach (string file in files)
                {
                    File.Copy(file, Path.Combine(temp, Path.GetFileName(file)));
                }

                ContentSet noRank = ContentLoader.Load(temp);
                Assert.That(noRank.Rankings, Is.Null);
                var sim = new Simulation(noRank, 1, _ => new SilentSource());
                YearSnapshotEventArgs? last = null;
                sim.YearCompleted += (sender, snapshot) => last = snapshot;
                sim.Run(2);
                Assert.That(last!.Countries.All(item => item.Ranking == PowerRanking.Empty), Is.True);
                Assert.That(sim.DominanceEras, Is.Empty);
            }
            finally
            {
                Directory.Delete(temp, true);
            }
        }

        private static PairList Pair(string first, double scoreA, string second, double scoreB)
        {
            var categories = RankingKeys.Categories.ToDictionary(key => key, key => 1.0);
            var rankA = new PowerRanking(1, scoreA, RankingKeys.Superpower, categories);
            var rankB = new PowerRanking(2, scoreB, RankingKeys.GreatPower, categories);
            return new PairList { (first, rankA), (second, rankB) };
        }
    }
}
