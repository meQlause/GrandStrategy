using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class IdentityWarAndDeterminismTests
    {
        [Test]
        public void MismatchedProvinceBuildsHigherSeparatismPressureThanCoreProvince()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var byId = content.Countries.ToDictionary(item => item.CountryId);
            ProvinceLifeRules lifeRules = content.ProvinceFocus!.Life;
            var life = new ProvinceLife(lifeRules, byId);
            IdentityProfile bumiraId = byId["bumira"].Identity;
            var open = new[]
            {
                Sample("bumira_b1_1", life.Mismatch("bumira_b1_1", bumiraId)),
                Sample("bumira_b3_1", life.Mismatch("bumira_b3_1", bumiraId)),
            };
            var people = new Dictionary<string, double> { { "bumira_b1_1", 0.5 }, { "bumira_b3_1", 0.5 } };
            var satisfaction = ProvinceMood.Satisfy(open, people, new Dictionary<string, double>(people), lifeRules);
            var pressure = new Dictionary<string, double>();
            ProvinceMood.Press(satisfaction, pressure, lifeRules);

            Assert.That(satisfaction["bumira_b1_1"], Is.LessThan(satisfaction["bumira_b3_1"]));
            Assert.That(pressure["bumira_b1_1"], Is.GreaterThan(pressure["bumira_b3_1"]));
        }

        [Test]
        public void OccupationResistanceReducesExtractionAndRaisesGarrisonDrain()
        {
            ModelSet withRes = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            ModelSet noRes = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            withRes.War.Map.Occupy("bumira_b3_1", "ardenia");
            noRes.War.Map.Occupy("bumira_b3_1", "ardenia");
            OccupationRules occWith = withRes.War.Rules.Terms.Occupation;
            OccupationRules occNone = occWith.WithIdentity(IdentityRules.None);

            OccupationModifiers.Apply(withRes.War.Map, withRes.ById, occWith, null);
            OccupationModifiers.Apply(noRes.War.Map, noRes.ById, occNone, null);
            double gainedWith = withRes.ById["ardenia"].Modifiers.Resolve("tambang", 0.0);
            double gainedNone = noRes.ById["ardenia"].Modifiers.Resolve("tambang", 0.0);
            Assert.That(gainedWith, Is.LessThan(gainedNone));

            OccupationLevy.Collect(withRes.War.Map, withRes.ById, occWith, null);
            OccupationLevy.Collect(noRes.War.Map, noRes.ById, occNone, null);
            double mineralWith = withRes.ById["ardenia"].Ledger.Get("mineral");
            double mineralNone = noRes.ById["ardenia"].Ledger.Get("mineral");
            Assert.That(mineralWith, Is.LessThan(mineralNone));
        }

        [Test]
        public void OccupationResistanceRaisesGarrisonDrainForMismatchedProvince()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Country ardeniaA = content.Countries.Single(item => item.CountryId == "ardenia").Clone();
            Country ardeniaB = ardeniaA.Clone();
            var sampleHigh = Sample("bumira_b3_1", 0.8);
            sampleHigh.IsOccupied = true;
            var sampleLow = Sample("bumira_b1_1", 0.1);
            sampleLow.IsOccupied = true;
            ProvinceLifeRules life = content.ProvinceFocus!.Life;
            IntegrationPolicyRule policy = IntegrationPolicyRule.Default;
            ProvinceMonthlyStep.Garrison(ardeniaA, sampleHigh, life, policy);
            ProvinceMonthlyStep.Garrison(ardeniaB, sampleLow, life, policy);
            Assert.That(ardeniaA.Ledger.Get("pasukan"), Is.LessThan(ardeniaB.Ledger.Get("pasukan")));
        }

        [Test]
        public void KinMinorityInTargetProvinceReducesWarDeclarationCost()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var map = new TerritoryMap(content.Countries);
            Country ardenia = content.Countries.Single(item => item.CountryId == "ardenia");
            var steps = new Dictionary<string, int>();
            WarRules rules = content.World.Politics.War;
            var withKin = new WarContext(rules, map, new WarBook(), "ardenia").WithIdentity(ardenia.Identity);
            var noKin = new WarContext(rules, map, new WarBook(), "ardenia");

            double kinCost = DeclareCost(WarCandidates.Build(withKin, steps, 1.0), "bumira");
            double baseCost = DeclareCost(WarCandidates.Build(noKin, steps, 1.0), "bumira");
            Assert.That(kinCost, Is.LessThan(baseCost));
        }

        [Test]
        public void SimulationWithIdentityAndForecastingIsDeterministicByteForByte()
        {
            string runA = RunTrace(17, 12, null);
            string runB = RunTrace(17, 12, null);
            Assert.That(runA, Is.EqualTo(runB));

            string probing = RunTrace(17, 8, id => new ProbingSource());
            string silent = RunTrace(17, 8, id => new SilentSource());
            Assert.That(probing, Is.EqualTo(silent));
        }

        private static ProvinceSample Sample(string provinceId, double mismatch)
        {
            return new ProvinceSample
            {
                ProvinceId = provinceId,
                CountryId = "bumira",
                Health = 0.2,
                Output = 0.0,
                CulturalMismatch = mismatch,
            };
        }

        private static double DeclareCost(IReadOnlyList<Candidate> candidates, string targetId)
        {
            bool IsTarget(Candidate item) =>
                item.Edit.War?.Kind == WarMoveKind.Declare && item.Edit.War.TargetId == targetId;
            return candidates.Single(IsTarget).Cost;
        }

        private static string RunTrace(long seed, int years, System.Func<string, IDecisionSource?>? sources)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var sim = new Simulation(content, seed, sources);
            var lines = new List<string>();
            sim.YearCompleted += (sender, args) => lines.Add(FormatYear(args));
            sim.Run(years);
            return string.Join("\n", lines);
        }

        private static string FormatYear(YearSnapshotEventArgs year)
        {
            string body = string.Join("|", year.Countries.Select(FormatCountry));
            return year.Year.ToString(CultureInfo.InvariantCulture) + "|" + body;
        }

        private static string FormatCountry(CountrySnapshot item)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            string diversity = item.Diversity.ToString("F6", culture);
            string stability = item.Society.Stability.ToString("F6", culture);
            string people = item.Stocks["pekerja"].ToString("F2", culture);
            return item.CountryId + ":" + diversity + ":" + stability + ":" + people;
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            string popId = world.Population.PopulationStockId;
            var society = new SocietyModel(world.Politics.Society, popId, content.Identity);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
