using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using GS.Trade;
using NUnit.Framework;
using Shares = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class IdentityIntegrationTests
    {
        [Test]
        public void DiverseCountryHasLowerStabilityUnderStressThanHomogeneous()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Country diverse = content.Countries.Single(item => item.CountryId == "ardenia").Clone();
            Country uniform = diverse.Clone();
            var monoEthnic = new Shares { { "arden", 1.0 } };
            var monoReligion = new Shares { { "cahaya", 1.0 } };
            uniform.UpdateIdentity(new IdentityProfile(monoEthnic, monoReligion, diverse.Identity.Ancestry));

            double diverseStability = StabilityAfterStress(content, diverse);
            double uniformStability = StabilityAfterStress(content, uniform);
            Assert.That(diverseStability, Is.LessThan(uniformStability));
        }

        [Test]
        public void BilateralIdentityAddsAffinityAndFrictionAroundNeutralThreshold()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var byId = content.Countries.ToDictionary(item => item.CountryId);
            var ids = byId.Keys.ToList();
            var book = new DiplomacyBook(DiplomacyRules.None, 1);
            var relations = new RelationBook(RelationRules.None, ids);
            var context = new DiplomacyContext(book, relations, "ardenia", 2001);
            context.WithIdentity(byId["ardenia"].Identity, byId, content.Identity);

            Assert.That(context.RelationTo("cyrenex"), Is.GreaterThan(0.0));
            Assert.That(context.RelationTo("bumira"), Is.LessThan(0.0));
        }

        [Test]
        public void DiasporaAndSharedIdentityReduceTradeLinkCosts()
        {
            double spentWithId = SettledImportCost(true, false);
            double spentNoId = SettledImportCost(false, false);
            Assert.That(spentWithId, Is.LessThan(spentNoId));

            double spentDiaspora = SettledImportCost(true, true);
            Assert.That(spentDiaspora, Is.LessThan(spentWithId));
        }

        [Test]
        public void MigrationShiftsAncestryAndDiversityAndSlowsIntegration()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            Country ardenia = models.ById["ardenia"];
            Country bumira = models.ById["bumira"];
            double diversityBefore = ardenia.Identity.Diversity;
            bumira.Ledger.Remove("pangan", bumira.Ledger.Get("pangan") * 0.9);
            models.Society.ResetStability("bumira", 0.12);
            models.Finance.Adopt("ardenia", OpenImmigration(models.Finance, "ardenia"));
            var migration = new MigrationStep(content.World.Population, content.Identity);
            IReadOnlyList<MigrationFlow> flows = MigrationNodes.Run(models.LiveCountries(), models, migration);

            Assert.That(flows.Any(flow => flow.Target == "ardenia"), Is.True);
            Assert.That(ardenia.Identity.Ancestry.GetValueOrDefault("bumira"), Is.GreaterThan(0.0));
            Assert.That(ardenia.Identity.Diversity, Is.Not.EqualTo(diversityBefore));

            double diverseInteg = IntegrationCoverage(content, ardenia.Clone(), models);
            Country mono = ardenia.Clone();
            mono.UpdateIdentity(new IdentityProfile(new Shares { { "arden", 1.0 } }, null, null));
            double monoInteg = IntegrationCoverage(content, mono, models);
            Assert.That(diverseInteg, Is.LessThan(monoInteg));
        }

        [Test]
        public void EthicalTechTriggersPressStabilityByReligiousShareWithoutForecastLeak()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            Country bumira = models.ById["bumira"];
            Country cyrenex = models.ById["cyrenex"];
            Country ardenia = models.ById["ardenia"];
            EthicsTrigger trigger = content.Identity.EthicsTriggers[0];
            double needed = EthicsThreshold(content, trigger.BranchId, trigger.MinTier);
            models.Research!.State("bumira").AddKnowledge(trigger.BranchId, needed);
            models.Research.State("cyrenex").AddKnowledge(trigger.BranchId, needed);

            IdentityStep.ApplyEthics(bumira, models);
            IdentityStep.ApplyEthics(cyrenex, models);
            IdentityStep.ApplyEthics(ardenia, models);

            double bumiraStab = bumira.Modifiers.Resolve(SocietyKeys.Stability, 1.0);
            double cyrenexStab = cyrenex.Modifiers.Resolve(SocietyKeys.Stability, 1.0);
            double ardeniaStab = ardenia.Modifiers.Resolve(SocietyKeys.Stability, 1.0);
            Assert.That(bumiraStab, Is.LessThan(cyrenexStab));
            Assert.That(cyrenexStab, Is.LessThan(1.0));
            Assert.That(ardeniaStab, Is.EqualTo(1.0));

            var plan = new ForecastPlan(new StreamKey(1, 2000, 0), 2, new HashSet<string>(models.ById.Keys));
            var desk = new PolicyDesk();
            var label = new CandidateLabel(CandidateKind.Keep, "tetap", 0.0, new List<LeverMove>());
            var keep = new Candidate(label, new PolicyEdit(new Dictionary<string, int>(), null), 0.0, 0);
            new CountryForecaster(models, ardenia, desk, plan).Forecast(new[] { keep });
            Assert.That(ardenia.Modifiers.Resolve(SocietyKeys.Stability, 1.0), Is.EqualTo(1.0));
        }

        private static double StabilityAfterStress(ContentSet content, Country country)
        {
            var society = new SocietyModel(content.World.Politics.Society, "pekerja", content.Identity);
            var stress = new Shares { { "pangan", 0.65 }, { "energi", 0.65 } };
            return Enumerable.Range(0, 3).Select(_ => StepOne(country, society, stress)).Last();
        }

        private static double StepOne(Country country, SocietyModel society, Shares poor)
        {
            country.Coverage.Record(poor);
            society.Step(country);
            return society.Read(country.CountryId).Stability;
        }

        private static double IntegrationCoverage(ContentSet content, Country country, ModelSet models)
        {
            string poolId = content.World.Population.Migration.Stocks.PoolId;
            country.Ledger.Add(poolId, country.Ledger.Get("pekerja") * 0.025);
            PopulationRules pop = content.World.Population;
            WarRules war = content.World.Politics.War;
            var step = new PopulationStep(pop, models.Finance, models.Society, war);
            step.Apply(country);
            return country.Coverage.Average(SocietyKeys.Integration);
        }

        private static double SettledImportCost(bool withIdentity, bool withDiaspora)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Country ardenia = content.Countries.Single(item => item.CountryId == "ardenia");
            Country cyrenex = content.Countries.Single(item => item.CountryId == "cyrenex");
            if (withDiaspora)
            {
                var ancestry = new Shares { { "ardenia", 0.85 }, { "cyrenex", 0.15 } };
                IdentityProfile baseProfile = cyrenex.Identity;
                cyrenex.UpdateIdentity(new IdentityProfile(baseProfile.Ethnicity, baseProfile.Religion, ancestry));
            }

            foreach (string stockId in content.World.Economy.Trade.Tradable)
            {
                ardenia.Ledger.Remove(stockId, ardenia.Ledger.Get(stockId));
            }

            ardenia.Ledger.Add("uang", 50000.0);
            cyrenex.Ledger.Add("pangan", 20000.0);
            IdentityRules rules = withIdentity ? content.Identity : IdentityRules.None;
            var world = new TradeWorld(TradeSetupOf(content, rules), content.Countries);
            double moneyBefore = ardenia.Ledger.Get("uang");
            var seats = content.Countries.Select(item => SeatOf(item, content)).ToList();
            world.Settle(seats);
            return moneyBefore - ardenia.Ledger.Get("uang");
        }

        private static Participant SeatOf(Country country, ContentSet content)
        {
            var policy = content.World.Economy.Finance.Policies[country.CountryId].Trade;
            var seat = new Participant(country.CountryId, country.Ledger, policy, 1.0);
            seat.SetIdentity(country.Identity);
            return seat;
        }

        private static FiscalPolicy OpenImmigration(FinanceModel finance, string id) =>
            finance.Policy(id).With(new Dictionary<string, int> { { MigrationKeys.Immigration, 2 } });

        private static TradeSetup TradeSetupOf(ContentSet data, IdentityRules identity)
        {
            MoneyBook money = data.World.Economy.Finance.Rules.Money;
            var setup = new TradeSetup(data.World.Economy.Trade, data.World.Population, data.Recipes, money);
            return setup.WithIdentity(identity);
        }

        private static double EthicsThreshold(ContentSet content, string branchId, int minTier) =>
            content.Research!.Branches.First(item => item.BranchId == branchId).Tiers[minTier - 1].Threshold + 10.0;

        private static ModelSet CreateModels(ContentSet content) => ModelSet.Build(content, 1);
    }
}
