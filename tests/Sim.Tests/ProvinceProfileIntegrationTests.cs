using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ProvinceProfileIntegrationTests
    {
        private static readonly string[] ArdeniaScope = { "ardenia" };

        [Test]
        public void IntegrationPolicySpendsCapitalAndUpkeepReducesAccrual()
        {
            ModelSet models = Models(out _);
            string target = models.War.Map.OwnedBy("cyrenex").First();
            models.War.Map.Annex(target, "bumira");
            var actors = new ActorStep(models, new SeededRandom(1), 1, _ => new SilentSource());
            Assert.That(actors.SetProvinceIntegration("ardenia", target, "lunak"), Is.False);
            Assert.That(actors.SetProvinceIntegration("bumira", "bumira_b1_1", "lunak"), Is.False);
            Assert.That(actors.SetProvinceIntegration("bumira", target, "bogus"), Is.False);
            double capBefore = actors.Read("bumira").Capital;
            Assert.That(actors.SetProvinceIntegration("bumira", target, "lunak"), Is.True);
            Assert.That(actors.SetProvinceIntegration("bumira", target, "lunak"), Is.False);
            double cost = models.Focus!.Rules.Life.IntegrationPolicy("lunak").CapitalCost;
            Assert.That(actors.Read("bumira").Capital, Is.EqualTo(capBefore - cost).Within(1e-9));
            Assert.That(AccrueYear(true), Is.LessThan(AccrueYear(false)));
        }

        [Test]
        public void SoftPolicyLowersOutputButAcceleratesIntegrationAndDecay()
        {
            ModelSet soft = Models(out _);
            ModelSet std = Models(out _);
            string id = soft.War.Map.OwnedBy("cyrenex").First();
            AnnexAndSeed(soft, id, 0.50);
            AnnexAndSeed(std, id, 0.50);
            soft.Focus!.Life.Integration.SetPolicy(id, "lunak");

            Assert.That(soft.Focus.Contribution(id, "pabrik"), Is.LessThan(std.Focus!.Contribution(id, "pabrik")));
            for (int year = 0; year < 3; year++)
            {
                soft.Focus.AdvanceLife(new[] { soft.ById["bumira"] });
                std.Focus.AdvanceLife(new[] { std.ById["bumira"] });
            }

            double softInteg = soft.Focus.Life.Integration.ProfileOf(id)!.Integration;
            double stdInteg = std.Focus.Life.Integration.ProfileOf(id)!.Integration;
            Assert.That(softInteg, Is.GreaterThan(stdInteg));
            Assert.That(soft.Focus.Life.Separatism(id), Is.LessThan(std.Focus.Life.Separatism(id)));
        }

        [Test]
        public void HardPolicyRaisesSecessionThresholdAndDrainsTroopsMoneyReputation()
        {
            ModelSet hard = Models(out _);
            ModelSet std = Models(out _);
            string id = hard.War.Map.OwnedBy("cyrenex").First();
            AnnexAndSeed(hard, id, 0.72);
            AnnexAndSeed(std, id, 0.72);
            hard.Society.ResetStability("bumira", 0.35);
            std.Society.ResetStability("bumira", 0.35);
            hard.Focus!.Life.Integration.SetPolicy(id, "keras");

            Assert.That(new SecessionStep(hard, 1, (_, _, _) => { }).Step(2016), Is.Empty);
            Assert.That(new SecessionStep(std, 1, (_, _, _) => { }).Step(2016), Is.Not.Empty);
            ModelSet hardMonth = Models(out _);
            ModelSet stdMonth = Models(out _);
            AnnexAndSeed(hardMonth, id, 0.50);
            AnnexAndSeed(stdMonth, id, 0.50);
            hardMonth.Focus!.Life.Integration.SetPolicy(id, "keras");
            Country hardCountry = hardMonth.ById["bumira"];
            Country stdCountry = stdMonth.ById["bumira"];
            hardCountry.Ledger.Add("reputasi", 50.0);
            stdCountry.Ledger.Add("reputasi", 50.0);
            hardMonth.Focus.AdvanceMonth(new[] { hardCountry });
            stdMonth.Focus!.AdvanceMonth(new[] { stdCountry });
            Assert.That(hardCountry.Ledger.Get("pasukan"), Is.LessThan(stdCountry.Ledger.Get("pasukan")));
            Assert.That(hardCountry.Ledger.Get("uang"), Is.LessThan(stdCountry.Ledger.Get("uang")));
            Assert.That(hardCountry.Ledger.Get("reputasi"), Is.LessThan(stdCountry.Ledger.Get("reputasi")));
        }

        [Test]
        public void AiBuildsAndAdoptsIntegrationPolicyForAnnexedProvince()
        {
            ModelSet models = Models(out ContentSet content);
            models.Finance.Relieve("ardenia", new DebtRelief(1.0, 0.0));
            var tax = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 3, [FiscalPolicy.ConsumptionTax] = 2 };
            models.Finance.Adopt("ardenia", models.Finance.Policy("ardenia").With(tax));
            List<string> annexed = models.War.Map.OwnedBy("cyrenex").Take(3).ToList();
            foreach (string id in annexed)
            {
                models.War.Map.Annex(id, "ardenia");
                models.War.Damage.Inflict(id, "perumahan", 0.85);
            }

            models.Focus!.Life.OnAnnexed(annexed, "ardenia", 2000, 0.75);
            IReadOnlyList<Candidate> built = IntegrationCandidates.Build(models, "ardenia", 2.0);
            Assert.That(built.Count, Is.EqualTo(3));
            Assert.That(built.Any(item => item.Edit.Integration?.PolicyId == "lunak"), Is.True);
            ActorRules rules = content.World.Politics.Actors;
            var decider = new ForecastDecider(rules.Scoring, rules.Policy.Packages);
            var actors = new ActorStep(models, new SeededRandom(1), 1, _ => decider);
            bool adopted = false;
            for (int year = 2000; year <= 2010 && !adopted; year++)
            {
                actors.Run(year);
                adopted = actors.Desk("ardenia").Advance().Any(edit => edit.Integration != null);
            }

            Assert.That(adopted, Is.True);
        }

        [Test]
        public void FullIntegrationTurnsAnnexedProvinceIntoCoreAndResetsPolicy()
        {
            ModelSet models = Models(out _);
            models.ById["bumira"].Ledger.Add("kesehatan", 25000.0);
            string id = models.War.Map.OwnedBy("cyrenex").First();
            AnnexAndSeed(models, id, 0.20);
            models.Focus!.Life.Integration.SetPolicy(id, "lunak");
            Country[] scope = { models.ById["bumira"] };
            for (int year = 0; year < 30; year++)
            {
                models.Focus.AdvanceLife(scope);
            }

            ProvinceProfileReading? profile = models.Focus.Life.Integration.ReadProfile(id);
            Assert.That(profile!.IntegrationStage, Is.EqualTo("wilayah_inti"));
            Assert.That(profile.IntegrationPolicy, Is.EqualTo("standar"));
            Assert.That(models.Focus.Life.Integration.IsForeignAnnexed(id, models.War.Map, "bumira"), Is.False);
        }

        [Test]
        public void AnnexGraceYearsBlocksEarlySecessionAndForkIsPartialAndDeterministic()
        {
            ModelSet models = Models(out _);
            List<string> provinces = models.War.Map.OwnedBy("cyrenex").ToList();
            models.War.SetYear(2005);
            provinces.ForEach(id => models.War.Map.Annex(id, "bumira"));
            models.Focus!.Life.OnAnnexed(provinces, "bumira", 2005, 0.90);
            models.Society.ResetStability("bumira", 0.35);
            var step = new SecessionStep(models, 1, (_, _, _) => { });
            Assert.That(step.Step(2007), Is.Empty);
            Assert.That(step.Step(2020), Is.Not.Empty);

            ProvinceLife forked = models.Focus.Life.Fork(models.War.Map.ProvincesOf(ArdeniaScope));
            Assert.That(forked.Integration.ProfileOf("ardenia_a1_1"), Is.Not.Null);
            Assert.That(forked.Integration.ProfileOf("bumira_b1_1"), Is.Null);

            var simA = new Simulation(ContentLoader.Load(DataDirectory.Find()), 7);
            var simB = new Simulation(ContentLoader.Load(DataDirectory.Find()), 7);
            simA.Run(5);
            simB.Run(5);
            double eduA = simA.ReadProvinceProfile("bumira_b1_1")!.Education;
            double eduB = simB.ReadProvinceProfile("bumira_b1_1")!.Education;
            Assert.That(eduA, Is.EqualTo(eduB));
        }

        private static double AccrueYear(bool setSoft)
        {
            ModelSet models = Models(out _);
            string target = models.War.Map.OwnedBy("cyrenex").First();
            models.War.Map.Annex(target, "bumira");
            var actors = new ActorStep(models, new SeededRandom(1), 1, _ => new SilentSource());
            double cost = 0.0;
            if (setSoft)
            {
                actors.SetProvinceIntegration("bumira", target, "lunak");
                cost = models.Focus!.Rules.Life.IntegrationPolicy("lunak").CapitalCost;
            }

            actors.Run(2000);
            return actors.Read("bumira").Capital + cost;
        }

        private static void AnnexAndSeed(ModelSet models, string provinceId, double separatism)
        {
            models.War.Map.Annex(provinceId, "bumira");
            models.Focus!.Life.OnAnnexed(new[] { provinceId }, "bumira", 2000, separatism);
        }

        private static ModelSet Models(out ContentSet content)
        {
            content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
