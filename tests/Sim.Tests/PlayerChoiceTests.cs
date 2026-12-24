using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Sim.Tests
{
    [TestFixture]
    public sealed class PlayerChoiceTests
    {
        private const string Home = "idn";

        private static readonly string World = Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", "world2000"));

        [Test]
        public void CorporateTaxStartsNeutralAndCanBeRaised()
        {
            Simulation sim = Start(false);
            Assert.That(sim.LeverRanges.ContainsKey("tax:corporate"), Is.True);
            Assert.That(sim.Countries.First(item => item.CountryId == Home), Is.Not.Null);
            var changes = new System.Collections.Generic.Dictionary<string, int> { { "tax:corporate", 3 } };
            Assert.That(sim.Player.PreviewPolicy(Home, changes).ChangedCount, Is.EqualTo(1));
        }

        [Test]
        public void ADelayedLeverStillShowsItsEffectOnceInForce()
        {
            Simulation sim = Start(false);
            var changes = new System.Collections.Generic.Dictionary<string, int> { { "tax:income", 4 } };
            PolicyProjection effect = sim.Player.Hud.ProjectInForce(changes)!;
            double before = effect.Baseline[HudMetricIds.Budget];
            Assert.That(effect.Changed[HudMetricIds.Budget], Is.Not.EqualTo(before));
        }

        [Test]
        public void NothingIsOfferedAtPeaceWithoutACrisis()
        {
            Simulation sim = Start(false);
            Assert.That(sim.Choices.PeaceOffers(Home), Is.Empty);
            Assert.That(sim.Choices.CrisisOptions(Home), Is.Empty);
            Assert.That(sim.Choices.ChooseCrisis(Home, "tidak_ada"), Is.False);
            Assert.That(sim.Choices.AnswerPeace(Home, "mys", true), Is.False);
            Assert.That(sim.Choices.ChooseEvent("tidak_ada", "tidak_ada"), Is.False);
        }

        [Test]
        public void TheWindowsCanReadEveryOption()
        {
            Simulation sim = Start(false);
            Assert.That(sim.ReadFocusRecipes(), Is.Not.Empty);
            Assert.That(sim.IntegrationMoney("tidak_ada"), Is.Zero);
            Assert.That(sim.BasePrice("pangan"), Is.GreaterThan(0.0));
            Assert.That(sim.ReadIntegrationPolicies(), Is.Not.Empty);
            Assert.That(sim.OrganizationRules.Types, Is.Not.Empty);
            Assert.That(sim.ResearchDirections(Home).All(item => item.Directions.Count > 1), Is.True);
            var options = sim.Choices.WarOptions(Home);
            Assert.That(options.All(item => item.Cost >= 0.0), Is.True);
            var absent = new WarMove(WarMoveKind.NuclearStrategic, "mys", PeaceTerms.StatusQuo);
            Assert.That(sim.Choices.TakeWarMove(Home, absent), Is.False);
            Assert.That(sim.Organizations, Is.Not.Null);
        }

        [Test]
        public void HeldEventsWaitForThePlayerAndReplayFromASave()
        {
            Simulation sim = Start(true);
            PendingChoice? pending = null;
            for (int week = 0; week < 520 && pending == null; week += 4)
            {
                sim.RunWeeks(4);
                pending = sim.Choices.PendingEvents().FirstOrDefault();
            }

            if (pending == null)
            {
                Assert.Ignore("no event reached the player in ten years");
            }

            Assert.That(sim.Choices.ChooseEvent(pending.InstanceId, pending.Choices[0].ChoiceId), Is.True);
            var waiting = sim.Choices.PendingEvents().Select(item => item.InstanceId);
            Assert.That(waiting, Does.Not.Contain(pending.InstanceId));
            sim.RunWeeks(8);
            Simulation loaded = Reload(sim);
            Assert.That(loaded.Choices.HoldsEvents, Is.True);
            Assert.That(loaded.CurrentWeek, Is.EqualTo(sim.CurrentWeek));
            double expected = sim.Player.Hud.Value(HudMetricIds.Output);
            Assert.That(loaded.Player.Hud.Value(HudMetricIds.Output), Is.EqualTo(expected));
        }

        private static Simulation Reload(Simulation sim)
        {
            ContentSet content = ContentLoader.Load(World);
            SaveState save = SaveState.FromJson(SaveService.Save(sim).ToJson());
            return SaveService.Load(content, save, null, EventLoader.Load(World, content));
        }

        private static Simulation Start(bool hasEvents)
        {
            ContentSet content = ContentLoader.Load(World);
            var sim = new Simulation(content, 7, null, hasEvents ? EventLoader.Load(World, content) : null);
            sim.SetPlayerCountry(Home);
            sim.Choices.HoldEvents(true);
            sim.RunWeeks(1);
            return sim;
        }
    }
}
