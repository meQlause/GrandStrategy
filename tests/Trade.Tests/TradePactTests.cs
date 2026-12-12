using System.Collections.Generic;
using GS.Core;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Trading
{
    [TestFixture]
    public sealed class TradePactTests
    {
        private static readonly string[] BothIds = { "alpha", "beta" };
        private static readonly List<string> Foods = new List<string> { TradeFixture.Food };

        [Test]
        public void TradePactDiscountsLinkAndTariffCostsAndRaisesRelation()
        {
            double plainRemaining = RunSingleTrade(false, out _);
            double pactRemaining = RunSingleTrade(true, out TradeWorld pactWorld);

            Assert.That(pactRemaining, Is.GreaterThan(plainRemaining));
            Assert.That(pactWorld.Relations.Get("alpha", "beta"), Is.GreaterThan(0.01));
            Assert.That(pactWorld.Relations.Get("beta", "alpha"), Is.GreaterThan(0.01));
        }

        [Test]
        public void SanctionAgainstTradePactPartnerBreaksThePactAutomatically()
        {
            DiplomacyBook book = NewBook();
            book.AddTradePact("alpha", "beta");
            TradeWorld world = WorldWith(book);
            Participant actor = TradeFixture.Seat("alpha", 0.0, 0.0, Stance("sanction:beta", 1.0));
            Participant partner = TradeFixture.Seat("beta", 100.0, 100.0);

            world.Settle(new[] { actor, partner });

            Assert.That(book.HasTradePact("alpha", "beta"), Is.False);
            Assert.That(world.Relations.Get("beta", "alpha"), Is.LessThan(0.0));
        }

        [Test]
        public void ForkIsolatesDiplomacyBookChangesFromOriginalWorld()
        {
            DiplomacyBook book = NewBook();
            book.AddTradePact("alpha", "beta");
            TradeWorld world = WorldWith(book);
            TradeWorld forecast = world.ForkForForecast(BothIds);
            Participant actor = TradeFixture.Seat("alpha", 0.0, 0.0, Stance("sanction:beta", 1.0));
            Participant partner = TradeFixture.Seat("beta", 100.0, 100.0);

            forecast.Settle(new[] { actor, partner });

            Assert.That(forecast.Diplomacy!.HasTradePact("alpha", "beta"), Is.False);
            Assert.That(book.HasTradePact("alpha", "beta"), Is.True);
        }

        [Test]
        public void EconomicBlocDiscountsTradeAndTakesBestDiscountWithBilateralPact()
        {
            var bloc = new OrganizationTypeRule("blok_ekonomi", 2, 4, 0.0)
                .WithCosts(1.0, 0.5, 0.5)
                .WithEffects(false, 0.75, 0.8, 0.0);
            var orgRules = new OrganizationRules(4, 2, 2, new[] { bloc });
            var baseRules = new DiplomacyRules(NewBilateral(), BalancingRules.None);
            var book = new DiplomacyBook(baseRules.WithSystems(orgRules, EspionageRules.None));
            book.Organizations.Create("alpha", "beta", "blok_ekonomi", 2000);
            double blocRemaining = RunWithBook(book);
            double plainRemaining = RunSingleTrade(false, out _);
            double pactRemaining = RunSingleTrade(true, out _);

            Assert.That(blocRemaining, Is.GreaterThan(pactRemaining));
            Assert.That(pactRemaining, Is.GreaterThan(plainRemaining));
        }

        private static double RunSingleTrade(bool withPact, out TradeWorld world)
        {
            DiplomacyBook book = NewBook();
            if (withPact)
            {
                book.AddTradePact("alpha", "beta");
            }

            world = WorldWith(book);
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0, Stance("tariff:pangan", 0.4));
            world.Settle(new[] { seller, buyer });
            return buyer.Ledger.Get("uang");
        }

        private static double RunWithBook(DiplomacyBook book)
        {
            TradeWorld world = WorldWith(book);
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0, Stance("tariff:pangan", 0.4));
            world.Settle(new[] { seller, buyer });
            return buyer.Ledger.Get("uang");
        }

        private static BilateralRules NewBilateral() =>
            new BilateralRules(2, 3, 2, 2)
                .WithThresholds(0.15, 0.0)
                .WithCosts(1.0, 0.8, 0.7, 0.5)
                .WithTradeEffects(0.5, 0.5, 0.02);

        private static DiplomacyBook NewBook() => new DiplomacyBook(NewBilateral());

        private static TradeWorld WorldWith(DiplomacyBook book)
        {
            var needs = new List<Need> { new Need(TradeFixture.Food, 0.1, true) };
            var flat = new DeclineCurve(1.0, 1.0);
            var curve = new TransitionCurve(new TransitionCurves(flat, flat, flat), 1.0, "edu");
            var people = new PopulationRules("pekerja", TradeFixture.Food, new DemographyRates(0, 0, 0, curve), needs);
            var hold = new Dictionary<string, double>();
            var reserve = new ReserveRules(new List<double> { 1.0, 3.0, 6.0 }, 0.5, 1.0, hold);
            var local = new ScarcityRule(0.3, 1.0, 3.0);
            var prices = new PriceRules(new WorldPriceRule(0.8, 0.5, 0.4, 3.0), local, 0.25);
            var links = new LinkCosts(0.20, 0.40);
            var rules = new TradeRules(Foods, links, reserve, prices).WithRelations(TradeFixture.Relations(0.0));
            var money = new MoneyBook("uang", new Dictionary<string, double> { { TradeFixture.Food, 1.0 } });
            var countries = new List<Country> { Country("alpha", "p1", "p2"), Country("beta", "p2", "p1") };
            return new TradeWorld(new TradeSetup(rules, people, new List<Recipe>(), money), countries, book);
        }

        private static Country Country(string id, string province, string neighbour)
        {
            var provinces = new List<Province>
            {
                new Province(province, new List<string> { neighbour }, new ProvinceTraits("dataran", 1.0, 1.0)),
            };
            return new Country(id, new StockLedger(), new Dictionary<string, double>(), provinces);
        }

        private static Dictionary<string, double> Stance(string key, double value)
        {
            return new Dictionary<string, double> { { key, value } };
        }
    }
}
