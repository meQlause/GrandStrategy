using System.Linq;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class WarFeedTests
    {
        [Test]
        public void DeclaredWarIsReadableBeforeTheYearClosesAndStaysQueued()
        {
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), 11);
            sim.RunWeeks(1);
            Assert.That(sim.ReadWarNow("ardenia").AtWar, Is.False);
            Assert.That(sim.Player.DeclareWar("ardenia", "cyrenex"), Is.True);
            Assert.That(sim.ReadWarNow("ardenia").OpponentId, Is.EqualTo("cyrenex"));
            var first = sim.PendingWarEvents();
            Assert.That(first.Any(item => item.Kind == WarEventKind.Declared), Is.True);
            Assert.That(sim.PendingWarEvents(), Is.EqualTo(first));
            Assert.That(sim.ReadFronts().Count, Is.EqualTo(1));
            Assert.That(sim.ReadMovedGround(), Is.Empty);
            Assert.That(sim.ReadOccupations(), Is.Empty);
        }
    }
}
