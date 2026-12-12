using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class B6Part1EconomicDepthTests
    {
        [Test]
        public void ResourceDepletionReducesReserveRatioAndExtractionModifier()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            DepletionRules rules = content.World.Economy.Finance.Rules.Depletion;
            Assert.That(rules.IsActive, Is.True);
            var sim = new Simulation(content, 1, _ => new SilentSource());
            CountrySnapshot? first = null;
            CountrySnapshot? last = null;
            sim.YearCompleted += (_, args) =>
            {
                CountrySnapshot ardenia = args.Countries.Single(item => item.CountryId == "ardenia");
                first ??= ardenia;
                last = ardenia;
            };
            sim.Run(15);
            Assert.That(last!.ResourceReserve, Is.LessThan(first!.ResourceReserve));
            Country country = sim.Countries.Single(item => item.CountryId == "ardenia");
            double withDepletion = country.Modifiers.Resolve("tambang", 1.0);
            country.Modifiers.RemoveSource(FinanceKeys.DepletionSource);
            double withoutDepletion = country.Modifiers.Resolve("tambang", 1.0);
            Assert.That(withDepletion, Is.LessThan(withoutDepletion));
        }

        [Test]
        public void ContagionReducesTrustAndAppliesDemandShockModifier()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            Country country = content.Countries.Single(item => item.CountryId == "ardenia").Clone();
            var coverage = world.Population.Needs.ToDictionary(item => item.StockId, _ => 1.0);
            finance.SetContagion("ardenia", 0.0);
            finance.BeginMonth(country);
            finance.EndMonth(country, coverage, 0.7);
            double cleanFactor = country.Modifiers.Resolve("pabrik", 1.0);
            finance.SetContagion("ardenia", 0.8);
            finance.BeginMonth(country);
            finance.EndMonth(country, coverage, 0.7);
            double shockedFactor = country.Modifiers.Resolve("pabrik", 1.0);
            Assert.That(shockedFactor, Is.LessThan(cleanFactor));
        }

        [Test]
        public void ConditionalLoanRestoresTrustAddsDebtAndAppliesStabilityPenalty()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var options = content.World.Politics.Actors.Policy.Options;
            CrisisOption loan = options.Single(item => item.OptionId == "pinjaman_bersyarat");
            Assert.That(loan.Relief, Is.Not.Null);
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            Country country = content.Countries.Single(item => item.CountryId == "ardenia").Clone();
            var coverage = world.Population.Needs.ToDictionary(item => item.StockId, _ => 1.0);
            finance.Relieve("ardenia", new DebtRelief(0.0, 0.5, 0.0));
            finance.BeginMonth(country);
            finance.EndMonth(country, coverage, 0.6);
            finance.CloseYear(country);
            FinanceReading before = finance.Read("ardenia");
            finance.Relieve("ardenia", loan.Relief!);
            finance.BeginMonth(country);
            finance.EndMonth(country, coverage, 0.6);
            finance.CloseYear(country);
            FinanceReading after = finance.Read("ardenia");
            Assert.That(after.Trust, Is.GreaterThan(before.Trust));
            Assert.That(after.Debt, Is.GreaterThan(before.Debt));
            Assert.That(country.Modifiers.Resolve(SocietyKeys.Stability, 1.0), Is.LessThan(1.0));
        }

        [Test]
        public void QualityStandardTradesFactoryVolumeForHigherCivilQuality()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var sim = new Simulation(content, 1, _ => new SilentSource());
            CountrySnapshot? bumira = null;
            CountrySnapshot? cyrenex = null;
            sim.YearCompleted += (_, args) =>
            {
                bumira = args.Countries.Single(item => item.CountryId == "bumira");
                cyrenex = args.Countries.Single(item => item.CountryId == "cyrenex");
            };
            sim.Run(2);
            Assert.That(cyrenex!.Finance.CivilQuality, Is.GreaterThan(bumira!.Finance.CivilQuality));
            Country lowCountry = sim.Countries.Single(item => item.CountryId == "bumira");
            Country highCountry = sim.Countries.Single(item => item.CountryId == "cyrenex");
            double lowFactor = lowCountry.Modifiers.Resolve("pabrik", 1.0);
            double highFactor = highCountry.Modifiers.Resolve("pabrik", 1.0);
            Assert.That(lowFactor, Is.GreaterThan(highFactor));
        }
    }
}
