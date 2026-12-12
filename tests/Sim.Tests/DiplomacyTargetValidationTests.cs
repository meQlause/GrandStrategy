using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class DiplomacyTargetValidationTests
    {
        [Test]
        public void DirectCountryDiplomacyRejectsSelfAndUnknownTargetsBeforeSpending()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 23, id => new SilentSource());
            var selfOffer = new DiplomacyMove(DiplomacyMoveKind.ProposeAlliance, "ardenia");
            var missingOffer = new DiplomacyMove(DiplomacyMoveKind.ProposeTradePact, "missing");
            var missingOrganization = new DiplomacyMove(DiplomacyMoveKind.CreateOrganization, "missing", "badan_riset");
            Assert.That(!simulation.ProposeDiplomacy("ardenia", selfOffer), Is.True);
            Assert.That(!simulation.ProposeDiplomacy("ardenia", missingOffer), Is.True);
            Assert.That(!simulation.ProposeDiplomacy("ardenia", missingOrganization), Is.True);
            Assert.That(simulation.PendingDiplomacyOffers("ardenia"), Is.Empty);
        }
    }
}
