using System.Collections.Generic;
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
    public sealed class OutlookReaderTests
    {
        [Test]
        public void TheAverageKeepsTheMeanOfEveryYearButTheFinalStateOfTheLastOne()
        {
            Outlook average = OutlookReader.Average(new[] { Year(0.2, 0.1), Year(0.4, 0.3), Year(0.6, 0.9) });
            Assert.That(average.Metrics["stock"], Is.EqualTo(0.4333333333).Within(1e-6));
            Assert.That(average.Satisfaction["group"], Is.EqualTo(0.4).Within(1e-9));
            Assert.That(average.Final["stock"], Is.EqualTo(0.9));
        }

        [Test]
        public void LivingStandardInOutlookAppliesWarModifiersAndSaturates()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            Country ardenia = models.ById["ardenia"];
            ardenia.Ledger.Add("tabungan", 50000.0);
            RunYear(models, ardenia);
            double baseline = ReadLivingStandard(models, "ardenia");

            models.War.Damage.Inflict("ardenia_a1_1", "perumahan", 0.9);
            models.War.Damage.Month(models.War.Map, models.ById);
            double damaged = ReadLivingStandard(models, "ardenia");

            Assert.That(baseline, Is.GreaterThan(0.0).And.LessThan(1.0));
            Assert.That(damaged, Is.LessThan(baseline));

            ardenia.Ledger.Add("uang", 1e6);
            ardenia.Ledger.Add("barang_industri", 1e6);
            RunYear(models, ardenia);
            Assert.That(models.Finance.Read("ardenia").LivingStandard, Is.GreaterThan(20.0));
            Assert.That(ReadLivingStandard(models, "ardenia"), Is.LessThan(1.0));
        }

        [Test]
        public void DebtAgendaMetricUsesAReferenceScaleWhenOutputIsTiny()
        {
            double emptyDebt = OutlookReader.NormalizeDebtRatio(0.0, 0.0009, 40000.0, 0.5);
            double reserve = OutlookReader.NormalizeDebtRatio(-3638.91, 0.0009, 40000.0, 0.5);
            double debt = OutlookReader.NormalizeDebtRatio(20000.0, 0.0009, 40000.0, 0.5);
            double equalOutputDebt = OutlookReader.NormalizeDebtRatio(20000.0, 40000.0, 40000.0, 0.5);

            Assert.That(emptyDebt, Is.EqualTo(0.0));
            Assert.That(reserve, Is.EqualTo(-0.15385).Within(0.0001));
            Assert.That(debt, Is.EqualTo(0.5).Within(1e-9));
            Assert.That(equalOutputDebt, Is.EqualTo(debt));
        }

        private static double ReadLivingStandard(ModelSet models, string countryId)
        {
            IReadOnlyList<AssetValue> assets = models.Content.World.Politics.Actors.Scoring.Forecast.Assets;
            var inputs = new MetricInputs(models, countryId, false);
            return OutlookReader.Metrics(models.ById[countryId], inputs, assets)[SocietyKeys.LivingStandard];
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }

        private static void RunYear(ModelSet models, Country country)
        {
            WorldRules world = models.Content.World;
            var population = new PopulationStep(world.Population, models.Finance, models.Society, world.Politics.War);
            for (int month = 0; month < TickScheduler.MonthsPerYear; month++)
            {
                models.Runner.Run(TickTier.Monthly, country, population, null);
            }

            models.Society.Step(country);
            models.Finance.CloseYear(country);
        }

        private static Outlook Year(double satisfaction, double stock)
        {
            var group = new Dictionary<string, double> { { "group", satisfaction } };
            var metrics = new Dictionary<string, double> { { "stock", stock } };
            return new Outlook(group, metrics, metrics);
        }
    }
}
