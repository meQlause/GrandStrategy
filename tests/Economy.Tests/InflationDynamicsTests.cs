using System.Collections.Generic;
using GS.Core;
using GS.Economy;
using NUnit.Framework;

namespace GS.Tests.Economy
{
    [TestFixture]
    public sealed class InflationDynamicsTests
    {
        private static readonly Dictionary<string, double> BaseWorld = new Dictionary<string, double>
        {
            { "pangan", 6.0 },
            { "energi", 4.0 },
        };

        [Test]
        public void HighDeficitRaisesPriceLevelInflationAndPressesLenderTrust()
        {
            FinanceModel calmModel = BuildDynamicModel(0.01, out Country calmCountry);
            FinanceModel deficitModel = BuildDynamicModel(0.35, out Country deficitCountry);
            RunYear(calmModel, calmCountry, BaseWorld);
            RunYear(deficitModel, deficitCountry, BaseWorld);
            FinanceReading calm = calmModel.Read("one");
            FinanceReading deficit = deficitModel.Read("one");
            Assert.That(deficit.PriceLevel, Is.GreaterThan(calm.PriceLevel));
            Assert.That(deficit.Inflation, Is.GreaterThan(calm.Inflation));
            Assert.That(deficit.Inflation, Is.GreaterThan(0.0));
            Assert.That(deficit.Trust, Is.LessThan(calm.Trust));
        }

        [Test]
        public void EnergyPriceSpikeRaisesDomesticPriceLevelAndInflation()
        {
            FinanceModel calmModel = BuildDynamicModel(0.01, out Country calmCountry);
            FinanceModel shockModel = BuildDynamicModel(0.01, out Country shockCountry);
            var spike = new Dictionary<string, double> { { "pangan", 6.0 }, { "energi", 12.0 } };
            RunYear(calmModel, calmCountry, BaseWorld);
            RunYear(shockModel, shockCountry, spike);
            FinanceReading calm = calmModel.Read("one");
            FinanceReading shocked = shockModel.Read("one");
            Assert.That(shocked.PriceLevel, Is.GreaterThan(calm.PriceLevel));
            Assert.That(shocked.Inflation, Is.GreaterThan(calm.Inflation));
            Assert.That(shocked.Trust, Is.LessThan(calm.Trust));
        }

        [Test]
        public void LegacyTwoArgInflationRulesRemainUnchangedAcrossMonths()
        {
            var legacy = new InflationRules(2.0, 0.05);
            var money = new MoneyBook("uang", FinanceFixture.Money.Prices, legacy);
            var budget = new Dictionary<string, double> { { "welfare", 0.3 } };
            Country country = FinanceFixture.Country();
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.05, 0.0), budget, 50.0, money);
            RunYear(model, country, BaseWorld);
            Assert.That(model.Level("one"), Is.EqualTo(1.0).Within(1e-12));
            Assert.That(model.Read("one").Inflation, Is.EqualTo(0.0).Within(1e-12));
        }

        [Test]
        public void DynamicPricesRespectConfiguredBounds()
        {
            InflationRules rules = new InflationRules(1.0, 0.05)
                .WithDrivers(0.5, 0.0, 0.0, 0.5)
                .WithBounds(0.02, 1.0, 0.75, 1.35);
            var money = new MoneyBook("uang", FinanceFixture.Money.Prices, rules);
            var budget = new Dictionary<string, double> { { "welfare", 0.5 } };
            Country country = FinanceFixture.Country();
            FinanceModel model = FinanceFixture.Model(FinanceFixture.Taxes(0.0, 0.0), budget, 500.0, money);
            var spike = new Dictionary<string, double> { { "pangan", 6.0 }, { "energi", 24.0 } };
            for (int year = 0; year < 4; year++)
            {
                RunYear(model, country, spike);
            }

            Assert.That(model.Level("one"), Is.InRange(0.75, 1.35));
            Assert.That(model.Level("one"), Is.EqualTo(1.35).Within(1e-9));
        }

        private static FinanceModel BuildDynamicModel(double welfareShare, out Country country)
        {
            InflationRules inflation = new InflationRules(1.0, 0.05)
                .WithDrivers(0.2, 0.05, 0.05, 0.08)
                .WithBounds(0.06, 1.2, 0.5, 5.0);
            var money = new MoneyBook("uang", FinanceFixture.Money.Prices, inflation);
            var budget = new Dictionary<string, double> { { "welfare", welfareShare } };
            country = FinanceFixture.Country();
            return FinanceFixture.Model(FinanceFixture.Taxes(0.1, 0.0), budget, 10.0, money);
        }

        private static void RunYear(FinanceModel model, Country country, IReadOnlyDictionary<string, double> world)
        {
            var quote = new MarketQuote(world, new Dictionary<string, double>());
            for (int month = 0; month < 12; month++)
            {
                model.SetMarket("one", quote);
                FinanceFixture.Month(model, country);
            }

            model.CloseYear(country);
        }
    }
}
