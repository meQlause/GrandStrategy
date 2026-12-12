using System;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class EspionageMathTests
    {
        [Test]
        public void EstimateScalesWithResearchAiAndBureaucracyAndClamps()
        {
            EspionageRules rules = NewRules();
            EspionageOperationRule operation = rules.OperationOf("curi_teknologi")!;
            var neutral = new EspionageProfile(0.0, 0.0, 0.0);
            var strongAttacker = new EspionageProfile(1.0, 1.0, 0.5);
            var strongDefender = new EspionageProfile(0.5, 1.0, 1.0);

            EspionageOutcome even = EspionageMath.Estimate(rules, operation, neutral, neutral);
            EspionageOutcome advantaged = EspionageMath.Estimate(rules, operation, strongAttacker, neutral);
            EspionageOutcome defended = EspionageMath.Estimate(rules, operation, neutral, strongDefender);

            Assert.That(even.SuccessChance, Is.EqualTo(0.45).Within(1e-9));
            Assert.That(even.DetectChance, Is.EqualTo(0.30).Within(1e-9));
            Assert.That(advantaged.SuccessChance, Is.GreaterThan(even.SuccessChance));
            Assert.That(advantaged.DetectChance, Is.LessThan(even.DetectChance));
            Assert.That(defended.SuccessChance, Is.LessThan(even.SuccessChance));
            Assert.That(defended.DetectChance, Is.GreaterThan(even.DetectChance));

            var extreme = new EspionageProfile(20.0, 20.0, 20.0);
            EspionageOutcome capped = EspionageMath.Estimate(rules, operation, extreme, neutral);
            Assert.That(capped.SuccessChance, Is.EqualTo(0.90).Within(1e-9));
            Assert.That(capped.DetectChance, Is.EqualTo(0.05).Within(1e-9));
        }

        [Test]
        public void ResolveUsesDeterministicRollsAndDiplomacyBookTracksDirectionalCooldown()
        {
            EspionageRules rules = NewRules();
            EspionageOperationRule operation = rules.OperationOf("curi_teknologi")!;
            var estimate = new EspionageOutcome(0.6, 0.25);

            EspionageOutcome winHidden = EspionageMath.Resolve(estimate, 0.59, 0.25);
            EspionageOutcome failCaught = EspionageMath.Resolve(estimate, 0.60, 0.24);

            Assert.That(winHidden.Succeeded, Is.True);
            Assert.That(winHidden.Detected, Is.False);
            Assert.That(failCaught.Succeeded, Is.False);
            Assert.That(failCaught.Detected, Is.True);
            Assert.That(operation.RelationPenalty, Is.EqualTo(0.2));
            Assert.That(operation.ReputationPenalty, Is.EqualTo(0.1));
            Assert.That(operation.EffectMagnitude, Is.EqualTo(0.25));
            Assert.That(rules.AiBranchId, Is.EqualTo("kecerdasan_buatan"));
            Assert.That(rules.ReputationStockId, Is.EqualTo("reputasi"));
            Assert.Throws<ArgumentOutOfRangeException>(() => EspionageMath.Resolve(estimate, 1.0, 0.5));

            var baseRules = new DiplomacyRules(BilateralRules.None, BalancingRules.None);
            DiplomacyRules diplomacyRules = baseRules.WithSystems(OrganizationRules.None, rules);
            var book = new DiplomacyBook(diplomacyRules);
            book.MarkEspionageCooldown("ardenia", "bumira", 2005);

            Assert.That(book.IsEspionageOnCooldown("ardenia", "bumira", 2006), Is.True);
            Assert.That(book.IsEspionageOnCooldown("bumira", "ardenia", 2006), Is.False);
            Assert.That(book.IsEspionageOnCooldown("ardenia", "bumira", 2007), Is.False);
            book.RemoveCountry("bumira");
            Assert.That(book.IsEspionageOnCooldown("ardenia", "bumira", 2006), Is.False);
        }

        private static EspionageRules NewRules()
        {
            var steal = new EspionageOperationRule("curi_teknologi", 1.0, 30.0, 0.45);
            EspionageOperationRule operation = steal.WithEffects(0.30, 0.20, 0.10, 0.25);
            return new EspionageRules(2, 2, "kecerdasan_buatan", "reputasi")
                .WithWeights(0.15, 0.15, 0.20, 0.10)
                .WithClamp(0.05, 0.90, 0.05, 0.95)
                .WithOperations(new[] { operation });
        }
    }
}
