using System.Collections.Generic;
using GS.Actors;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class PolicyDeskTests
    {
        private static readonly PolicyEdit Edit = new PolicyEdit(new Dictionary<string, int>(), null);

        [Test]
        public void AChangeTakesEffectOnlyAfterItsTransitionDelay()
        {
            var desk = new PolicyDesk();
            desk.Add(Edit, 2);
            Assert.That(desk.Advance(), Is.Empty);
            Assert.That(desk.Advance(), Is.Empty);
            Assert.That(desk.Advance(), Has.Count.EqualTo(1));
            Assert.That(desk.Count, Is.EqualTo(0));
        }

        [Test]
        public void ZeroDelayChangesAreAppliedOnTheNextAdvance()
        {
            var desk = new PolicyDesk();
            desk.Add(Edit, 0);
            Assert.That(desk.Advance(), Has.Count.EqualTo(1));
        }

        [Test]
        public void ACloneKeepsPendingChangesButNotLaterOnes()
        {
            var desk = new PolicyDesk();
            desk.Add(Edit, 1);
            PolicyDesk copy = desk.Clone();
            copy.Add(Edit, 0);
            Assert.That(desk.Count, Is.EqualTo(1));
            Assert.That(copy.Count, Is.EqualTo(2));
            Assert.That(copy.Advance(), Has.Count.EqualTo(1));
            Assert.That(desk.Advance(), Is.Empty);
        }
    }
}
