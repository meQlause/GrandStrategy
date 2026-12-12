using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class ContentLoaderTests
    {
        private const string Transition =
            "\"transition\":{\"schoolingStock\":\"pangan\",\"floor\":0.2,"
            + "\"costOfLiving\":{\"half\":0.5,\"steepness\":2},\"schooling\":{\"half\":5,\"steepness\":1},"
            + "\"prosperity\":{\"half\":2,\"steepness\":2}},";

        private const string PopulationWithoutFoodNeed =
            "{\"harvestWeather\":{\"recipe\":\"farm\",\"min\":1,\"max\":2},\"population\":{"
            + "\"populationStock\":\"pekerja\",\"foodStock\":\"pangan\","
            + Transition
            + "\"needs\":[]}}";

        private const string CountryWithShares =
            "[{\"id\":\"one\",\"stocks\":{},\"arahNegara\":0.4,\"stability\":0.6,\"groups\":{\"grp\":";

        private const string CountryWithBadDirection =
            "[{\"id\":\"one\",\"stocks\":{},\"arahNegara\":1.5,\"stability\":0.6,\"groups\":{\"grp\":1}}]";

        private const string WorldWithoutScaling =
            "{\"harvestWeather\":{\"recipe\":\"farm\",\"min\":1,\"max\":2},\"population\":{"
            + "\"populationStock\":\"pekerja\",\"foodStock\":\"pangan\","
            + Transition
            + "\"needs\":[{\"stock\":\"pangan\",\"perCapita\":1}]}}";

        [Test]
        public void MinimalContentLoads()
        {
            ContentSet content = ContentLoader.Load(new ContentFixture().Write());
            Assert.That(content.Stocks, Has.Count.EqualTo(2));
            Assert.That(content.Recipes[0].Flows.Outputs["pangan"], Is.EqualTo(1.0));
            Assert.That(content.Countries[0].Ledger.Get("pangan"), Is.EqualTo(5.0));
            Assert.That(content.Countries[0].Capacities["farm"], Is.EqualTo(2.0));
            Assert.That(content.Countries[0].Provinces[0].NeighbourIds[0], Is.EqualTo("p2"));
        }

        [Test]
        public void PriorityDecayAndPopulationRulesLoad()
        {
            string recipes = "[{\"id\":\"farm\",\"tier\":\"monthly\",\"priority\":4,\"outputs\":{\"pangan\":1}}]";
            string stocks =
                "[{\"id\":\"pangan\",\"name\":\"P\",\"decayRate\":0.1},{\"id\":\"pekerja\",\"name\":\"W\"}]";
            string directory = new ContentFixture().With("recipes.json", recipes).With("stocks.json", stocks).Write();
            ContentSet content = ContentLoader.Load(directory);
            Assert.That(content.Recipes[0].Priority, Is.EqualTo(4));
            Assert.That(content.Stocks[0].DecayRate, Is.EqualTo(0.1));
            Assert.That(content.World.Population.Rates.Starvation, Is.EqualTo(0.2));
            Assert.That(content.World.Population.Needs[0].PerCapita, Is.EqualTo(0.1));
        }

        [Test]
        public void SocietyAndScalingLoad()
        {
            ContentSet content = ContentLoader.Load(new ContentFixture().Write());
            SocietySetup society = content.World.Politics.Society;
            Assert.That(society.Rules.Groups[0].NeedWeights[SocietyKeys.Jobs], Is.EqualTo(1.0));
            Assert.That(society.Rules.Consequences.Productivity[0].Targets[0], Is.EqualTo("farm"));
            Assert.That(society.Rules.Reporting.Bands, Has.Count.EqualTo(2));
            Assert.That(society.Profiles["one"].Direction, Is.EqualTo(0.4));
            Assert.That(content.World.Economy.Scaling.Elasticity, Is.EqualTo(0.5));
        }

        [Test]
        public void FinanceLoadsRulesAndPolicyPerCountry()
        {
            FinanceSetup finance = ContentLoader.Load(new ContentFixture().Write()).World.Economy.Finance;
            Assert.That(finance.Rules.Spending.Categories, Has.Count.EqualTo(2));
            Assert.That(finance.Rules.Spending.Categories[0].IsTransfer, Is.True);
            Assert.That(finance.Rules.Spending.Categories[1].Curve!.Targets[0], Is.EqualTo(FinanceKeys.Mortality));
            Assert.That(finance.Rules.Lender.Crisis.EnterBelow, Is.EqualTo(0.4));
            Assert.That(finance.Policies["one"].Taxes.Corporate["farm"], Is.EqualTo(0.2));
            Assert.That(finance.Policies["one"].InitialDebt, Is.EqualTo(10.0));
            Assert.That(finance.Policies["one"].Taxes.Income, Is.EqualTo(0.05));
            Assert.That(finance.Policies["one"].Budget["welfare"], Is.EqualTo(0.05));
            Assert.That(finance.Policies["one"].Taxes.Informal, Is.EqualTo(0.3));
        }

        [Test]
        public void AnUnknownInitialLevelNameIsRejected()
        {
            var fixture = new ContentFixture().Edit("finance.json", "\"income\":\"rendah\"", "\"income\":\"mega\"");
            string dir = fixture.Write();
            var error = Assert.Throws<InvalidDataException>(() => ContentLoader.Load(dir));
            Assert.That(error!.Message, Does.Contain("mega"));
        }

        [Test]
        public void ShippedFinanceCoversEveryCountry()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Assert.That(content.World.Economy.Finance.Policies, Has.Count.EqualTo(3));
            Assert.That(content.World.Economy.Finance.Rules.Spending.Categories, Has.Count.EqualTo(6));
        }

        [Test]
        public void ShippedSocietyHasFourGroupsAndAProfilePerCountry()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Assert.That(content.World.Politics.Society.Rules.Groups, Has.Count.EqualTo(4));
            Assert.That(content.World.Politics.Society.Profiles, Has.Count.EqualTo(3));
        }

        [Test]
        public void ShippedContentHasThreeBorderingCountries()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Assert.That(content.Countries, Has.Count.EqualTo(3));
            Assert.That(content.Stocks, Has.Count.EqualTo(25));
            Assert.That(content.Stocks.Select(stock => stock.StockId), Does.Contain("cip"));
            Assert.That(content.Stocks.Select(stock => stock.StockId), Does.Contain("komputasi"));
            Assert.That(content.AiRules.IsActive, Is.True);
            Assert.That(content.Stocks.Select(stock => stock.StockId), Does.Contain("armada"));
            Assert.That(content.Stocks.Select(stock => stock.StockId), Does.Contain("pesawat"));
            Assert.That(content.Stocks.Select(stock => stock.StockId), Does.Contain("pertahanan_udara"));
            Assert.That(content.Stocks.Select(stock => stock.StockId), Does.Contain("rudal"));
            Assert.That(content.Stocks.Select(stock => stock.StockId), Does.Contain("hulu_ledak"));
        }

        [Test]
        public void ShippedNuclearRulesLoadEscalationSecondStrikeAndWinter()
        {
            NuclearRules nuclear = ContentLoader.Load(DataDirectory.Find()).World.Politics.War.Combat.Field.Nuclear;
            Assert.That(nuclear.IsActive, Is.True);
            Assert.That(nuclear.Delivery.StockId, Is.EqualTo("hulu_ledak"));
            Assert.That(nuclear.Delivery.BranchId, Is.EqualTo("nuklir_hulu_ledak"));
            Assert.That(nuclear.Escalation.Tactical.Payload.Warheads, Is.GreaterThan(0.0));
            Assert.That(nuclear.Escalation.Strategic.Payload.FalloutSpread, Is.GreaterThan(0.0));
            Assert.That(nuclear.SecondStrike.MinStock, Is.GreaterThan(0.0));
            Assert.That(nuclear.Winter.IsActive, Is.True);
        }

        [Test]
        public void ShippedAirTheaterLoadsAirAndDefenseSettings()
        {
            TheaterRule air = ContentLoader.Load(DataDirectory.Find()).World.Politics.War.Combat.Field.Theaters[0];
            Assert.That(air.StockId, Is.EqualTo("pesawat"));
            Assert.That(air.Defense.IsActive, Is.True);
            Assert.That(air.Defense.StockId, Is.EqualTo("pertahanan_udara"));
            Assert.That(air.Defense.Intercept, Is.GreaterThan(0.0));
            Assert.That(air.Defense.Cost, Is.GreaterThan(0.0));
            Assert.That(air.Defense.Attrition, Is.GreaterThan(0.0));
        }

        [Test]
        public void ShippedNavalRulesLoadFleetAndAmphibiousSettings()
        {
            NavalRules naval = ContentLoader.Load(DataDirectory.Find()).World.Politics.War.Combat.Field.Naval;
            Assert.That(naval.Zones, Does.Contain("laut_tengah"));
            Assert.That(naval.Fleet.StockId, Is.EqualTo("armada"));
            Assert.That(naval.Fleet.FuelPerFleet, Is.GreaterThan(0.0));
            Assert.That(naval.Amphibious.MinSuperiority, Is.GreaterThan(0.0));
            Assert.That(naval.Amphibious.ShoreDefence, Is.GreaterThan(0.0));
        }

        [TestCase("recipes.json", "[{\"id\":\"farm\",\"tier\":\"monthly\",\"outputs\":{\"ghost\":1}}]", "ghost")]
        [TestCase("recipes.json", "[{\"id\":\"farm\",\"tier\":\"monthly\",\"requires\":{\"ghost\":1}}]", "ghost")]
        [TestCase("recipes.json", "[{\"id\":\"farm\",\"tier\":\"daily\"}]", "daily")]
        [TestCase("recipes.json", "[{\"id\":\"f\",\"tier\":\"monthly\",\"inputs\":{\"pangan\":0}}]", "invalid")]
        [TestCase("countries.json", "[{\"id\":\"one\",\"stocks\":{\"ghost\":5}}]", "ghost")]
        [TestCase("countries.json", "[{\"id\":\"one\",\"capacity\":{\"ghost\":5}}]", "ghost")]
        [TestCase("countries.json", "[{\"id\":\"one\",\"provinces\":[{\"id\":\"p1\",\"neighbours\":[\"zz\"]}]}]", "zz")]
        [TestCase("stocks.json", "[{\"id\":\"a\",\"name\":\"A\"},{\"id\":\"a\",\"name\":\"B\"}]", "duplicate")]
        [TestCase("stocks.json", "[{\"id\":\"a\"}]", "name")]
        [TestCase("world.json", "{\"harvestWeather\":{\"recipe\":\"ghost\",\"min\":1,\"max\":2}}", "ghost")]
        [TestCase("world.json", "{\"harvestWeather\":{\"recipe\":\"farm\",\"min\":2,\"max\":1}}", "min")]
        [TestCase("stocks.json", "[{\"id\":\"a\",\"name\":\"A\",\"decayRate\":1.5}]", "decayRate")]
        [TestCase("world.json", "{\"harvestWeather\":{\"recipe\":\"farm\",\"min\":1,\"max\":2}}", "population")]
        [TestCase("world.json", PopulationWithoutFoodNeed, "food stock")]
        [TestCase("countries.json", CountryWithShares + "0.5}}]", "summing to 1")]
        [TestCase("countries.json", CountryWithShares + "1,\"ghost\":0}}]", "ghost")]
        [TestCase("countries.json", CountryWithBadDirection, "arahNegara")]
        [TestCase("world.json", WorldWithoutScaling, "capitalScaling")]
        [TestCase("stocks.json", "[{not json", "stocks.json")]
        [TestCase("finance.json", "{}", "fundsStock")]
        [TestCase("finance.json", "{\"fundsStock\":\"ghost\"}", "ghost")]
        public void InvalidContentNamesTheProblem(string file, string text, string expected)
        {
            string directory = new ContentFixture().With(file, text).Write();
            var error = Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
            Assert.That(error!.Message, Does.Contain(expected));
        }

        [Test]
        public void MissingFileIsReported()
        {
            var error = Assert.Throws<InvalidDataException>(() => ContentLoader.Load("no-such-directory"));
            Assert.That(error!.Message, Does.Contain("stocks.json"));
        }
    }
}
