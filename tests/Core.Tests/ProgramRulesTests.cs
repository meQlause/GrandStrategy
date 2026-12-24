using System.Collections.Generic;
using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class ProgramRulesTests
    {
        private static readonly ProgramEffect Half = new ProgramEffect("pabrik", 0.8, 0.02, 3.0);

        private static readonly ProgramEffect Full = new ProgramEffect("pabrik", 0.4, 0.05, 3.0);

        [Test]
        public void StayingAtTheStartingStepChangesNothing()
        {
            foreach (int step in new[] { 0, 1, 2 })
            {
                foreach (ProgramEffect effect in Package().Between(step, step))
                {
                    Assert.That(effect.Multiplier, Is.EqualTo(1.0).Within(1e-12));
                    Assert.That(effect.Addend, Is.EqualTo(0.0).Within(1e-12));
                }
            }
        }

        [Test]
        public void EffectsAreMeasuredFromTheStartingStep()
        {
            ProgramEffect raised = Package().Between(1, 2).Single();
            Assert.That(raised.Multiplier, Is.EqualTo(0.5).Within(1e-12));
            Assert.That(raised.Addend, Is.EqualTo(0.03).Within(1e-12));
            ProgramEffect removed = Package().Between(1, 0).Single();
            Assert.That(removed.Multiplier, Is.EqualTo(1.25).Within(1e-12));
            Assert.That(removed.Addend, Is.EqualTo(-0.02).Within(1e-12));
        }

        [Test]
        public void HabitGrowsFasterThanItFades()
        {
            var habit = new HabitRules(0.1, 0.02, 1.0);
            double used = habit.Next(0.0, 0.5);
            Assert.That(used, Is.EqualTo(0.05).Within(1e-12));
            Assert.That(habit.Next(used, 0.0), Is.EqualTo(0.049).Within(1e-12));
        }

        [Test]
        public void SlackRisesWithIdleWorkersAndLostOutput()
        {
            DemandRules demand = new DemandRules(1.0, 1.0, new List<string>()).WithSlack(0.02, 0.05, 0.04);
            Assert.That(demand.Slack(-0.1, -0.1), Is.EqualTo(0.0));
            Assert.That(demand.Slack(0.05, 0.0), Is.EqualTo(0.5).Within(1e-12));
            Assert.That(demand.Slack(0.05, 0.04), Is.GreaterThan(demand.Slack(0.05, 0.0)));
            Assert.That(demand.Slack(10.0, 10.0), Is.LessThan(1.0));
        }

        [Test]
        public void EmergencyNeedsHighInflationOrACommandState()
        {
            var rules = new EmergencyRules(0.05, 0.7);
            Assert.That(rules.IsMet(0.01, 0.3), Is.False);
            Assert.That(rules.IsMet(0.06, 0.3), Is.True);
            Assert.That(rules.IsMet(0.0, 0.8), Is.True);
            Assert.That(EmergencyRules.Always.IsMet(0.0, 0.0), Is.True);
        }

        [Test]
        public void ShiftKeepsNegativeChangesThatResolveWouldCut()
        {
            var modifiers = new ModifierSet();
            modifiers.Put("tuas:contoh", "belanja:usaha", 1.0, -0.02);
            Assert.That(modifiers.Shift("belanja:usaha"), Is.EqualTo(-0.02).Within(1e-12));
            Assert.That(modifiers.Shift("belanja:warga"), Is.EqualTo(0.0));
        }

        private static ProgramPackage Package()
        {
            var none = new List<ProgramEffect>();
            var levels = new List<IReadOnlyList<ProgramEffect>> { none, new[] { Half }, new[] { Full } };
            return new ProgramPackage("contoh", levels);
        }
    }
}
