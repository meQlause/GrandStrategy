using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ProvinceLifeTests
    {
        [Test]
        public void MigrationConservesPeopleAndMovesThemTowardHealthyFocus()
        {
            ProvinceLifeRules rules = ShippedLife();
            var people = new Dictionary<string, double> { { "a", 0.5 }, { "b", 0.5 } };
            var open = new List<ProvinceSample>
            {
                Sample("a", "pangan", 1.0, 1.0),
                Sample("b", "pertahanan", 0.2, 1.0),
            };
            double moved = ProvinceFlow.Migrate(open, people, rules);
            Assert.That(moved, Is.GreaterThan(0.0));
            Assert.That(people["a"] + people["b"], Is.EqualTo(1.0).Within(1e-12));
            Assert.That(people["a"], Is.GreaterThan(0.5));
        }

        [Test]
        public void SatisfactionFallsWithDamageAndRisesWithOutput()
        {
            ProvinceLifeRules rules = ShippedLife();
            var people = new Dictionary<string, double> { { "a", 0.5 }, { "b", 0.5 } };
            var initial = new Dictionary<string, double>(people);
            var open = new List<ProvinceSample> { Sample("a", "pangan", 1.0, 2.0), Sample("b", "pangan", 0.3, 0.5) };
            Dictionary<string, double> satisfaction = ProvinceMood.Satisfy(open, people, initial, rules);
            Assert.That(satisfaction["a"], Is.GreaterThan(satisfaction["b"]));
        }

        [Test]
        public void InequalityAndPressureLowerTheStabilityFactor()
        {
            ProvinceLifeRules rules = ShippedLife();
            var people = new Dictionary<string, double> { { "a", 0.5 }, { "b", 0.5 } };
            var even = new Dictionary<string, double> { { "a", 0.5 }, { "b", 0.5 } };
            var split = new Dictionary<string, double> { { "a", 0.8 }, { "b", 0.2 } };
            Assert.That(ProvinceMood.Spread(even, people), Is.EqualTo(0.0).Within(1e-12));
            double spread = ProvinceMood.Spread(split, people);
            Assert.That(spread, Is.EqualTo(0.3).Within(1e-9));
            Assert.That(ProvinceMood.Factor(0.0, 0.0, rules), Is.EqualTo(1.0));
            Assert.That(ProvinceMood.Factor(spread, 0.5, rules), Is.LessThan(1.0));
        }

        [Test]
        public void SeparatismPressureBuildsWhileProvinceStaysBelowThreshold()
        {
            ProvinceLifeRules rules = ShippedLife();
            var pressure = new Dictionary<string, double>();
            var lagging = new Dictionary<string, double> { { "a", 0.05 } };
            ProvinceMood.Press(lagging, pressure, rules);
            double first = pressure["a"];
            ProvinceMood.Press(lagging, pressure, rules);
            Assert.That(first, Is.GreaterThan(0.0));
            Assert.That(pressure["a"], Is.GreaterThan(first));
        }

        [Test]
        public void HealthyShareFallsWhenProvincesAreDamaged()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var map = new TerritoryMap(content.Countries);
            var damage = new ProvinceDamage(content.World.Politics.War.Combat.Field.Damage);
            Country home = content.Countries[0];
            Assert.That(RecruitShare.Healthy(map, damage, home.CountryId), Is.EqualTo(1.0).Within(1e-12));
            string stock = content.World.Politics.War.Combat.Field.Damage[0].StockId;
            damage.Inflict(home.Provinces[0].ProvinceId, stock, 0.5);
            double healthy = RecruitShare.Healthy(map, damage, home.CountryId);
            Assert.That(healthy, Is.LessThan(1.0));
            Assert.That(healthy, Is.GreaterThan(0.0));
        }

        [Test]
        public void CampusFocusReportsResearchersEachYear()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 1, _ => new SilentSource());
            Country home = content.Countries[0];
            string id = home.Provinces[0].ProvinceId;
            Assert.That(simulation.SetProvinceFocus(home.CountryId, id, "riset_pendidikan"), Is.True);
            double campus = 0.0;
            simulation.YearCompleted += (sender, args) =>
            {
                campus += args.Countries.Single(item => item.CountryId == home.CountryId).Province.Campus;
            };
            simulation.Run(2);
            Assert.That(campus, Is.GreaterThan(0.0));
        }

        [Test]
        public void OverstretchReducesStabilityFactorAboveFreeProvinces()
        {
            ProvinceLifeRules rules = ShippedLife();
            double withinFree = ProvinceMood.Factor(0.0, 0.0, rules.OverstretchFreeProvinces, rules);
            double over = ProvinceMood.Factor(0.0, 0.0, rules.OverstretchFreeProvinces + 4, rules);
            Assert.That(withinFree, Is.EqualTo(1.0).Within(1e-12));
            Assert.That(over, Is.LessThan(1.0));
        }

        [Test]
        public void AnnexedProvincesBuildSeparatismFasterThanHomeProvinces()
        {
            ProvinceLifeRules rules = ShippedLife();
            var pressure = new Dictionary<string, double>();
            var satisfaction = new Dictionary<string, double> { { "home", 0.35 }, { "annexed", 0.35 } };
            var annexed = new HashSet<string> { "annexed" };
            ProvinceMood.Press(satisfaction, pressure, rules, annexed);
            Assert.That(pressure["annexed"], Is.GreaterThan(pressure["home"]));
        }

        private static ProvinceLifeRules ShippedLife()
        {
            return ContentLoader.Load(DataDirectory.Find()).ProvinceFocus!.Life;
        }

        private static ProvinceSample Sample(string id, string focus, double health, double output)
        {
            return new ProvinceSample
            {
                ProvinceId = id,
                CountryId = "x",
                FocusId = focus,
                Health = health,
                Output = output,
            };
        }
    }
}
