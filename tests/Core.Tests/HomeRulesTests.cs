using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class HomeRulesTests
    {
        private static readonly HomeRules Homes = new HomeRules(0.003, 1.0, 2.0);

        [Test]
        public void EmptyHomesRaiseBirthsUpToTheLimit()
        {
            Assert.That(Homes.BirthFactor(1.0), Is.EqualTo(1.0));
            Assert.That(Homes.BirthFactor(1.3), Is.EqualTo(1.3).Within(1e-12));
            Assert.That(Homes.BirthFactor(5.0), Is.EqualTo(2.0));
            Assert.That(HomeRules.None.BirthFactor(1.3), Is.EqualTo(1.0));
        }

        [Test]
        public void HomesEmptyWhenPeopleLeaveAndDecaySlowly()
        {
            double shrunk = Homes.NextRoom(1.0, -0.01, 1.0);
            Assert.That(shrunk, Is.GreaterThan(1.0));
            Assert.That(Homes.NextRoom(shrunk, 0.0, 1.0), Is.GreaterThan(1.0).And.LessThan(shrunk));
            Assert.That(Homes.NextRoom(1.0, 0.02, 1.0), Is.EqualTo(1.0));
        }

        [Test]
        public void NewcomersFillTheHomesAndLeaversEmptyThem()
        {
            var age = new AgeStructure(0.2, 0.6, 0.2);
            age.Resettle(1000.0, 800.0);
            Assert.That(age.Room, Is.EqualTo(1.25).Within(1e-12));
            Assert.That(age.Clone().Room, Is.EqualTo(age.Room));
            age.Resettle(800.0, 1600.0);
            Assert.That(age.Room, Is.EqualTo(1.0));
        }
    }
}
