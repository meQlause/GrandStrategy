using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class GovernmentTests
    {
        private static readonly CapitalRules Rules = new CapitalRules(1.0, 3.0, 1.0, 0.5);

        [Test]
        public void CapitalAccruesFromStabilityAboveTheFloorAndStopsAtTheCap()
        {
            Government government = New();
            government.Accrue(0.75);
            Assert.That(government.Capital, Is.EqualTo(1.5).Within(1e-9));
            government.Accrue(1.0);
            government.Accrue(1.0);
            Assert.That(government.Capital, Is.EqualTo(3.0));
        }

        [Test]
        public void TheFillIsTheShareOfTheCapThePotHolds()
        {
            Government government = New();
            Assert.That(government.CapitalFill, Is.EqualTo(1.0 / 3.0).Within(1e-9));
            government.Grant(10.0);
            Assert.That(government.CapitalFill, Is.EqualTo(1.0));
        }

        [Test]
        public void NoCapitalAccruesAtOrBelowTheFloor()
        {
            Government government = New();
            government.Accrue(0.3);
            Assert.That(government.Capital, Is.EqualTo(1.0));
        }

        [Test]
        public void SpendingNeedsEnoughCapitalAndTakesItOnlyOnSuccess()
        {
            Government government = New();
            Assert.That(government.TrySpend(1.5), Is.False);
            Assert.That(government.Capital, Is.EqualTo(1.0));
            Assert.That(government.TrySpend(0.4), Is.True);
            Assert.That(government.Capital, Is.EqualTo(0.6).Within(1e-9));
        }

        [Test]
        public void AnAgendaBonusIsCappedLikeAnyOtherCapital()
        {
            Government government = New();
            government.Grant(10.0);
            Assert.That(government.Capital, Is.EqualTo(3.0));
        }

        [Test]
        public void BureaucracyScalesAccrualRateAndRaisesMaxCap()
        {
            Government government = New();
            government.SetBureaucracy(1.5, 1.0);
            government.Accrue(0.75);
            Assert.That(government.Capital, Is.EqualTo(1.75).Within(1e-9));
            Assert.That(government.MaxCap, Is.EqualTo(4.0).Within(1e-9));
            government.Grant(10.0);
            Assert.That(government.Capital, Is.EqualTo(4.0).Within(1e-9));
            Assert.That(government.CapitalFill, Is.EqualTo(1.0).Within(1e-9));
        }

        private static Government New()
        {
            return new Government(Rules, ActorFixture.NewLeader(0.5, ActorFixture.Trait("one", 1.0)));
        }
    }
}
