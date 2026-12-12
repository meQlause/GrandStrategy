using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ProvinceProfileD146Tests
    {
        private static readonly string[] Classes = { "tertinggal", "berkembang", "maju", "megapolitan" };

        [Test]
        public void ProfileIndicatorsAndClassesMatchRules()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var sim = new Simulation(content, 1, _ => new SilentSource());
            Assert.That(sim.ReadProvinceIntegration("bumira_b1_1"), Is.EqualTo("standar"));
            Assert.That(sim.SetProvinceIntegration("bumira", "bumira_b1_1", "lunak"), Is.False);
            ProvinceProfileReading? profile = sim.ReadProvinceProfile("cyrenex_c1_1");
            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.IntegrationStage, Is.EqualTo("wilayah_inti"));
            Assert.That(Classes, Does.Contain(profile.ProvinceClass));
            Assert.That(profile.EducationLevel, Is.Not.Empty);
            Assert.That(profile.IncomeLevel, Is.Not.Empty);
            Assert.That(profile.HealthLevel, Is.Not.Empty);
            Assert.That(profile.UrbanizationLevel, Is.Not.Empty);
            Assert.That(profile.YouthLevel, Is.Not.Empty);

            ProvinceProfileRules rules = content.ProvinceFocus!.Life.Profile;
            Assert.That(rules.ClassName(0.10), Is.EqualTo("tertinggal"));
            Assert.That(rules.ClassName(0.35), Is.EqualTo("berkembang"));
            Assert.That(rules.ClassName(0.60), Is.EqualTo("maju"));
            Assert.That(rules.ClassName(0.85), Is.EqualTo("megapolitan"));
        }

        [Test]
        public void ProfileEffectsDriveRecruitPool()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ProvinceProfileRules rules = content.ProvinceFocus!.Life.Profile;
            var young = new ProvinceProfileValues
            {
                Youth = 0.9,
                Health = 0.9,
                Income = 0.2,
                Integration = 1.0,
            };
            var richOld = new ProvinceProfileValues
            {
                Youth = 0.2,
                Health = 0.9,
                Income = 0.9,
                Integration = 1.0,
            };
            double youngPool = ProvinceProfileEffects.RecruitFactor(young, rules, false);
            double richPool = ProvinceProfileEffects.RecruitFactor(richOld, rules, false);
            Assert.That(youngPool, Is.GreaterThan(richPool));
        }

        [Test]
        public void ProfileEffectsDriveQualityAndEconomy()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ProvinceProfileRules rules = content.ProvinceFocus!.Life.Profile;
            var high = new ProvinceProfileValues
            {
                Education = 0.9,
                Urbanization = 0.8,
                Health = 0.8,
            };
            var low = new ProvinceProfileValues
            {
                Education = 0.1,
                Urbanization = 0.2,
                Health = 0.8,
            };
            double highQual = ProvinceProfileEffects.QualityFactor(new[] { high }, "unggul", rules);
            double lowQual = ProvinceProfileEffects.QualityFactor(new[] { low }, "unggul", rules);
            Assert.That(highQual, Is.GreaterThan(lowQual));
            double highEcon = ProvinceProfileEffects.EconomyFactor(high, "pabrik", "industri", rules);
            double lowEcon = ProvinceProfileEffects.EconomyFactor(low, "pabrik", "industri", rules);
            Assert.That(highEcon, Is.GreaterThan(lowEcon));
        }
    }
}
