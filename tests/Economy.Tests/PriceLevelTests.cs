using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class PriceLevelTests
    {
        private static readonly Dictionary<string, double> World = new Dictionary<string, double>
        {
            { "pangan", 6.0 },
            { "energi", 4.0 },
        };

        [Test]
        public void ADearerFoodPriceRaisesTheCostOfLiving()
        {
            double calm = CostOfLiving(0.1);
            double spike = CostOfLiving(0.2);
            Assert.That(spike, Is.GreaterThan(calm));
        }

        [Test]
        public void CustomsCreditedToTheTreasuryCountAsRevenue()
        {
            Assert.That(Revenue(50.0) - Revenue(0.0), Is.EqualTo(50.0).Within(1e-9));
        }

        [Test]
        public void PrintingMoneyRaisesThePriceLevelFillsTheReserveAndCostsTrust()
        {
            FinanceModel model = Model(out Country country);
            Run(model, country);
            model.CloseYear(country);
            FinanceReading before = model.Read("one");
            model.Relieve("one", new DebtRelief(0.0, 0.1, 0.2));
            model.CloseYear(country);
            FinanceReading after = model.Read("one");
            Assert.That(model.Level("one"), Is.EqualTo(1.4).Within(1e-9));
            Assert.That(after.NetDebtToOutput, Is.LessThan(before.NetDebtToOutput));
            Assert.That(after.Trust, Is.LessThan(before.Trust));
        }

        [Test]
        public void PrintingMoneyRaisesTheCostOfLivingBecauseWagesLagBehindPrices()
        {
            FinanceModel model = Model(out Country country);
            var cheap = new Dictionary<string, double> { { "pangan", 0.1 } };
            model.SetMarket("one", new MarketQuote(World, cheap));
            double before = Year(model, country);
            model.Relieve("one", new DebtRelief(0.0, 0.0, 0.5));
            model.SetMarket("one", new MarketQuote(World, cheap));
            Assert.That(Year(model, country), Is.GreaterThan(before));
        }

        private static FinanceModel Model(out Country country)
        {
            var inflation = new InflationRules(2.0, 0.05);
            var money = new MoneyBook("uang", FinanceFixture.Money.Prices, inflation);
            var budget = new Dictionary<string, double> { { "welfare", 0.01 } };
            country = FinanceFixture.Country();
            return FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), budget, 10.0, money);
        }

        private static void Run(FinanceModel model, Country country)
        {
            FinanceFixture.Month(model, country);
        }

        private static double Year(FinanceModel model, Country country)
        {
            Run(model, country);
            model.CloseYear(country);
            return model.Read("one").CostOfLiving;
        }

        private static double CostOfLiving(double premium)
        {
            FinanceModel model = Model(out Country country);
            var food = new Dictionary<string, double> { { "pangan", premium } };
            model.SetMarket("one", new MarketQuote(World, food));
            return Year(model, country);
        }

        private static double Revenue(double customs)
        {
            FinanceModel model = Model(out Country country);
            model.Credit("one", customs);
            Run(model, country);
            model.CloseYear(country);
            return model.Read("one").Revenue;
        }
    }
}
