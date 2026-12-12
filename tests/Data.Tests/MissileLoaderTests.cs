using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class MissileLoaderTests
    {
        private static readonly string[] DamageStocks = { "produksi", "infrastruktur", "perumahan" };

        [Test]
        public void ShippedMissileRulesAndResearchLeverLoad()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            MissileRules missiles = content.World.Politics.War.Combat.Field.Missiles;
            Assert.That(missiles.IsActive, Is.True);
            Assert.That(missiles.StockId, Is.EqualTo("rudal"));
            Assert.That(missiles.BranchId, Is.EqualTo("rudal"));
            Assert.That(missiles.Defense.StockId, Is.EqualTo("pertahanan_udara"));
            Assert.That(missiles.Defense.Cost, Is.GreaterThan(0.0));
            Assert.That(missiles.Defense.Intercept, Is.GreaterThan(0.0));
            Assert.That(missiles.Defense.SpeedScale, Is.GreaterThan(0.0));
            Assert.That(missiles.FireRate, Is.GreaterThan(0.0));
            Assert.That(missiles.ReachScale, Is.GreaterThan(0.0));
            Assert.That(missiles.Damage.Keys, Is.SupersetOf(DamageStocks));
            var levers = content.World.Politics.Actors.Policy.Levers;
            PolicyLever lever = levers.Single(item => item.Target == ResearchKeys.Budget);
            Assert.That(lever.Range.Levels, Has.Count.EqualTo(5));
            Assert.That(content.World.Economy.Finance.Policies["ardenia"].Steps[ResearchKeys.Budget], Is.EqualTo(2));
            Assert.That(content.World.Economy.Finance.Policies["bumira"].Steps[ResearchKeys.Budget], Is.EqualTo(2));
            Assert.That(content.World.Economy.Finance.Policies["cyrenex"].Steps[ResearchKeys.Budget], Is.EqualTo(2));
        }
    }
}
