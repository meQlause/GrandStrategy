using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Events;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class AiChainTests
    {
        [Test]
        public void ChipFabAndDataCenterProduceComputeDecayAndAccelerateResearch()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Country cyrenex = content.Countries.Single(item => item.CountryId == "cyrenex");
            cyrenex.Ledger.Add("mineral", 500.0);
            cyrenex.Ledger.Add("energi", 500.0);
            cyrenex.Ledger.Add("pendidikan", 400.0);
            ModelSet models = AiChainFixture.CreateModels(content);
            double chipsBefore = cyrenex.Ledger.Get("cip");
            double computeBefore = cyrenex.Ledger.Get("komputasi");
            AiChainFixture.RunMonth(cyrenex, models);
            Assert.That(cyrenex.Ledger.Get("cip"), Is.GreaterThan(chipsBefore));
            Assert.That(cyrenex.Ledger.Get("komputasi"), Is.GreaterThan(computeBefore));

            double withoutFab = cyrenex.Ledger.Get("cip");
            AiStep.ApplyDecay(cyrenex, content.AiRules);
            Assert.That(cyrenex.Ledger.Get("cip"), Is.LessThan(withoutFab));
            double boosted = AiChainFixture.RunResearch(250.0, 500.0);
            Assert.That(boosted, Is.GreaterThan(AiChainFixture.RunResearch(0.0, 500.0)));
            Assert.That(AiChainFixture.RunResearch(250.0, 0.0), Is.EqualTo(0.0));
        }

        [Test]
        public void HighAiTierAndComputeRaiseOutputAndIncreaseUnemployment()
        {
            ModelSet baseline = AiChainFixture.CreateModels(ContentLoader.Load(DataDirectory.Find()));
            ModelSet automated = AiChainFixture.CreateModels(ContentLoader.Load(DataDirectory.Find()));
            Country normal = baseline.ById["ardenia"];
            Country highAi = automated.ById["ardenia"];
            highAi.Ledger.Add("komputasi", 400.0);
            automated.Research!.State("ardenia").AddKnowledge("kecerdasan_buatan", 400.0);
            AiStep.ApplyModifiers(normal, baseline);
            AiStep.ApplyModifiers(highAi, automated);
            AiChainFixture.RunMonth(normal, baseline);
            AiChainFixture.RunMonth(highAi, automated);
            Assert.That(highAi.LastRuns["pabrik"].Rate, Is.GreaterThan(normal.LastRuns["pabrik"].Rate));
            Assert.That(highAi.IdleShare("pekerja"), Is.GreaterThan(normal.IdleShare("pekerja")));
        }

        [Test]
        public void DemocraticCountryWithAutomationUnemploymentChoosesUbiEmergently()
        {
            ModelSet democratic = AiChainFixture.PrepareAutomationStress("ardenia", 0.15, 0.25);
            (Verdict verdict, string note) = AiChainFixture.DecideUbi(democratic, "ardenia");
            Assert.That(verdict.Chosen.Edit.Changes.ContainsKey(AiKeys.UbiLever), Is.True, note);
            ModelSet fullWork = AiChainFixture.PrepareAutomationStress("ardenia", 0.15, 0.0);
            Verdict fullVerdict = AiChainFixture.DecideUbi(fullWork, "ardenia").Verdict;
            Assert.That(fullVerdict.Chosen.Edit.Changes.ContainsKey(AiKeys.UbiLever), Is.False);
        }

        [Test]
        public void AutomationDisruptionEventTriggersFromRealAutomationMetric()
        {
            string directory = DataDirectory.Find();
            ContentSet content = ContentLoader.Load(directory);
            EventCatalog catalog = EventLoader.Load(directory, content);
            ModelSet models = AiChainFixture.CreateModels(content);
            var state = new EventState(models, new EventReach(models), catalog.Tuning);
            EventTrigger trigger = catalog.Get("disrupsi_otomasi").Trigger;
            Assert.That(trigger.Holds(state, "ardenia"), Is.False);
            models.Research!.State("ardenia").AddKnowledge("kecerdasan_buatan", 400.0);
            models.ById["ardenia"].Ledger.Add("komputasi", 300.0);
            state.Begin(models.Research);
            Assert.That(state.Read("ardenia", EventKeys.AutomationLevel), Is.GreaterThan(0.20));
            Assert.That(trigger.Holds(state, "ardenia"), Is.True);
        }

        [Test]
        public void AiChainIsDeterministicByteForByteAcrossIdenticalSeeds() =>
            Assert.That(AiChainFixture.Trace(7, 25), Is.EqualTo(AiChainFixture.Trace(7, 25)));
    }
}
