using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class OrganizationDissolutionTests
    {
        [Test]
        public void DissolutionSnapshotKeepsTheOrganizationIdentityAndName()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 19, id => new SilentSource());
            simulation.SetPlayerCountry("ardenia");
            var snapshots = new List<YearSnapshotEventArgs>();
            simulation.YearCompleted += (sender, args) => snapshots.Add(args);
            var research = new DiplomacyMove(DiplomacyMoveKind.CreateOrganization, "bumira", "badan_riset");
            var defense = new DiplomacyMove(DiplomacyMoveKind.CreateOrganization, "cyrenex", "aliansi_militer");
            Assert.That(simulation.ProposeDiplomacy("ardenia", research), Is.True);
            simulation.Run(3);
            Assert.That(simulation.ProposeDiplomacy("ardenia", defense), Is.True);
            simulation.Run(1);
            Country ardenia = simulation.Countries.Single(item => item.CountryId == "ardenia");
            AssertOrgActive(ardenia, snapshots[snapshots.Count - 1]);
            simulation.Run(3);
            string orgId = FindOrganizationId(content, "badan_riset");
            var leave = new DiplomacyMove(DiplomacyMoveKind.LeaveOrganization, orgId);
            Assert.That(simulation.ProposeDiplomacy("ardenia", leave), Is.True);
            simulation.Run(1);
            Assert.That(ardenia.Modifiers.Resolve(DiplomacyKeys.ResearchTarget, 1.0), Is.EqualTo(1.0).Within(1e-9));
            AssertDissolutionRecorded(snapshots, orgId);
        }

        private static void AssertDissolutionRecorded(List<YearSnapshotEventArgs> snapshots, string orgId)
        {
            YearSnapshotEventArgs dissolved = snapshots[snapshots.Count - 1];
            IReadOnlyList<DiplomacyRecord> records = dissolved.DiplomacyEvents;
            DiplomacyRecord record = records.Single(item => item.Kind == "organisasi_bubar" && item.TargetId == orgId);
            bool wasActive = snapshots
                .Take(snapshots.Count - 1)
                .SelectMany(item => item.Countries)
                .SelectMany(item => item.Diplomacy.OrganizationNames)
                .Contains(record.Detail);
            bool isRemoved = !dissolved
                .Countries.Single(item => item.CountryId == "ardenia")
                .Diplomacy.OrganizationNames.Contains(record.Detail);
            Assert.That(record.ActorId, Is.EqualTo("ardenia"));
            Assert.That(record.Detail, Is.Not.Empty);
            Assert.That(wasActive, Is.True);
            Assert.That(isRemoved, Is.True);
        }

        private static void AssertOrgActive(Country ardenia, YearSnapshotEventArgs snapshot)
        {
            Assert.That(ardenia.Modifiers.Resolve(DiplomacyKeys.ResearchTarget, 1.0), Is.GreaterThan(1.05));
            Assert.That(ardenia.Modifiers.Resolve(MilitaryKeys.QualityPower, 1.0), Is.GreaterThan(1.05));
            CountrySnapshot active = snapshot.Countries.Single(item => item.CountryId == "ardenia");
            Assert.That(active.Diplomacy.OrganizationCount, Is.EqualTo(2));
            Assert.That(active.Diplomacy.OrganizationNames, Has.Count.EqualTo(2).And.All.Not.Empty);
        }

        private static string FindOrganizationId(ContentSet content, string typeId)
        {
            var book = new DiplomacyBook(content.Diplomacy, 19);
            Organization? created = book.Organizations.Create("ardenia", "bumira", typeId, 2000);
            return created!.OrganizationId;
        }
    }
}
