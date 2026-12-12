using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Events;
using GS.Sim;
using GS.Society;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ReconstructionTests
    {
        private static readonly string[] ExpectedChoices = { "bangun_cepat", "bangun_bertahap", "bantuan_asing" };

        [Test]
        public void ReconstructionModifierAcceleratesProvinceDamageRepair()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            IReadOnlyList<DamageKind> kinds = content.World.Politics.War.Combat.Field.Damage;
            var baseline = new ProvinceDamage(kinds);
            var boosted = new ProvinceDamage(kinds);
            const string province = "ardenia_a1_1";
            baseline.Inflict(province, "produksi", 0.4);
            boosted.Inflict(province, "produksi", 0.4);
            Country normal = FundedCountry(content, "ardenia");
            Country fast = FundedCountry(content, "ardenia");
            fast.Modifiers.Put(new Modifier("test", MilitaryKeys.Reconstruction, 2.0, 0.0));

            baseline.Repair(province, normal);
            boosted.Repair(province, fast);
            Assert.That(boosted.Read(province, "produksi"), Is.LessThan(baseline.Read(province, "produksi")));
            Assert.That(baseline.Read(province, "produksi"), Is.LessThan(0.4));

            var map = new TerritoryMap(content.Countries);
            baseline.Month(map, new Dictionary<string, Country> { { "ardenia", normal } });
            boosted.Month(map, new Dictionary<string, Country> { { "ardenia", fast } });
            Assert.That(boosted.Read(province, "produksi"), Is.LessThan(baseline.Read(province, "produksi")));

            fast.Modifiers.Put(new Modifier(MilitaryKeys.AidSource, MilitaryKeys.Reconstruction, 1.5, 0.0));
            for (int month = 0; month < 40; month++)
            {
                boosted.Month(map, new Dictionary<string, Country> { { "ardenia", fast } });
            }

            Assert.That(boosted.Read(province, "produksi"), Is.Zero);
            Assert.That(fast.Modifiers.Resolve(MilitaryKeys.Reconstruction, 1.0), Is.EqualTo(2.0).Within(1e-9));
        }

        [Test]
        public void ProvinceDamageMetricIgnoresRadiationAndTriggersReconstructionEvent()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            ModelSet models = CreateModels(content);
            var state = new EventState(models, new EventReach(models), catalog.Tuning);
            EventDefinition definition = catalog.Get("pembiayaan_rekonstruksi");
            const string province = "ardenia_a1_1";

            Assert.That(state.Read("ardenia", EventKeys.ProvinceDamage), Is.Zero);
            Assert.That(definition.Trigger.Holds(state, "ardenia"), Is.False);
            models.War.Damage.Inflict(province, "radiasi", 0.8);
            Assert.That(state.Read("ardenia", EventKeys.ProvinceDamage), Is.Zero);
            models.War.Damage.Inflict(province, "produksi", 0.5);
            Assert.That(state.Read("ardenia", EventKeys.ProvinceDamage), Is.EqualTo(0.125).Within(1e-9));
            Assert.That(definition.Trigger.Holds(state, "ardenia"), Is.True);
            var choiceIds = definition.Choices.Select(choice => choice.ChoiceId).ToList();
            Assert.That(choiceIds, Is.EqualTo(ExpectedChoices));
        }

        [Test]
        public void ReconstructionEventAppliesSpeedModifierAndStockCostWhenChosen()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            ModelSet models = CreateModels(content);
            models.War.Damage.Inflict("ardenia_a1_1", "produksi", 0.5);
            var state = new EventState(models, new EventReach(models), catalog.Tuning);
            var engine = new EventEngine(catalog, 1);
            EventInstance? raised = SpawnById(engine, state, "pembiayaan_rekonstruksi");

            Assert.That(raised, Is.Not.Null);
            EventResolution fastChoice = engine.Choose(raised!.InstanceId, "bangun_cepat", 0);
            Modifier mod = engine.ModifiersFor("ardenia", 1).Single();
            Assert.That(mod.TargetRecipeId, Is.EqualTo(MilitaryKeys.Reconstruction));
            Assert.That(mod.Multiplier, Is.GreaterThan(1.5));
            Assert.That(fastChoice.StockChanges["uang"], Is.LessThan(0.0));
        }

        private static EventInstance? SpawnById(EventEngine engine, EventState state, string eventId)
        {
            for (long tick = 0; tick < 50; tick++)
            {
                EventInstance? found = engine
                    .Spawn(state, tick)
                    .FirstOrDefault(item => item.Definition.EventId == eventId);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static Country FundedCountry(ContentSet content, string countryId)
        {
            Country country = content.Countries.Single(item => item.CountryId == countryId).Clone();
            country.Ledger.Add("barang_industri", 1000.0);
            country.Ledger.Add("uang", 10000.0);
            country.Ledger.Add("pekerja", 1000.0);
            return country;
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
