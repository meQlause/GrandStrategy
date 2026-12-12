using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class OrganizationCandidatesTests
    {
        private static readonly string[] ActiveThree = { "ardenia", "bumira", "cyrenex" };
        private static readonly string[] ActiveFour = { "ardenia", "bumira", "cyrenex", "delta" };

        [Test]
        public void BuildsCreateJoinAndLeaveCandidatesRespectingRelationsAndActiveIds()
        {
            DiplomacyBook book = NewBook(maxTotal: 3, maxPerCountry: 2);
            Organization joinable = book.Organizations.Create("bumira", "cyrenex", "blok_ekonomi", 2002)!;
            book.Organizations.Create("ardenia", "bumira", "aliansi_militer", 2003);

            var pairs = new Dictionary<string, RelationStart>
            {
                { "ardenia>bumira", new RelationStart(0.2, 0.2) },
                { "bumira>ardenia", new RelationStart(0.2, 0.2) },
                { "ardenia>cyrenex", new RelationStart(0.2, 0.2) },
                { "cyrenex>ardenia", new RelationStart(0.2, 0.2) },
                { "ardenia>delta", new RelationStart(-0.3, -0.3) },
                { "delta>ardenia", new RelationStart(-0.3, -0.3) },
            };
            var context = new DiplomacyContext(book, Relations(pairs), "ardenia", 2006);

            IReadOnlyList<Candidate> built = OrganizationCandidates.Build(context, ActiveFour, 1.5);
            var moves = built.Where(item => item.Label.Kind == CandidateKind.Organization).ToList();

            string joinId = joinable.OrganizationId;
            bool hasLeave = HasMove(moves, DiplomacyMoveKind.LeaveOrganization, "aliansi_militer", 1.05);
            bool hasJoin = HasMove(moves, DiplomacyMoveKind.JoinOrganization, joinId, 0.75);
            bool hasCreate = HasMove(moves, DiplomacyMoveKind.CreateOrganization, "cyrenex", 1.8);
            Assert.That(hasLeave, Is.True);
            Assert.That(hasJoin, Is.True);
            Assert.That(hasCreate, Is.True);
            Assert.That(moves.Any(item => item.Edit.Diplomacy!.TargetId == "delta"), Is.False);
        }

        [Test]
        public void RespectsMaxTotalMaxPerCountryAndCooldown()
        {
            DiplomacyBook book = NewBook(maxTotal: 1, maxPerCountry: 1);
            book.Organizations.Create("bumira", "cyrenex", "blok_ekonomi", 2002);
            var relations = Relations(new Dictionary<string, RelationStart>());
            var context = new DiplomacyContext(book, relations, "ardenia", 2005);

            IReadOnlyList<Candidate> cappedTotal = OrganizationCandidates.Build(context, ActiveThree, 1.0);
            bool hasCreate = cappedTotal.Any(item => item.Edit.Diplomacy?.Kind == DiplomacyMoveKind.CreateOrganization);
            Assert.That(hasCreate, Is.False);

            book.Organizations.MarkCooldown("ardenia", 2005);
            IReadOnlyList<Candidate> cooled = OrganizationCandidates.Build(context, ActiveThree, 1.0);
            Assert.That(cooled, Has.Count.EqualTo(1));
            Assert.That(cooled[0].Label.Kind, Is.EqualTo(CandidateKind.Keep));
        }

        private static bool HasMove(List<Candidate> moves, DiplomacyMoveKind kind, string targetOrType, double cost)
        {
            return moves.Any(item => Match(item, kind, targetOrType, cost));
        }

        private static bool Match(Candidate item, DiplomacyMoveKind kind, string targetOrType, double cost)
        {
            DiplomacyMove? move = item.Edit.Diplomacy;
            return move != null
                && move.Kind == kind
                && (move.TargetId == targetOrType || move.ExtraId == targetOrType)
                && System.Math.Abs(item.Cost - cost) < 1e-9;
        }

        private static DiplomacyBook NewBook(int maxTotal, int maxPerCountry)
        {
            var ally = new OrganizationTypeRule("aliansi_militer", 2, 4, 0.1).WithCosts(1.2, 0.6, 0.7);
            var bloc = new OrganizationTypeRule("blok_ekonomi", 2, 4, 0.0).WithCosts(1.0, 0.5, 0.5);
            var orgRules = new OrganizationRules(maxTotal, maxPerCountry, 2, new[] { ally, bloc });
            var baseRules = new DiplomacyRules(BilateralRules.None, BalancingRules.None);
            DiplomacyRules rules = baseRules.WithSystems(orgRules, EspionageRules.None);
            return new DiplomacyBook(rules);
        }

        private static RelationBook Relations(Dictionary<string, RelationStart> pairs)
        {
            var impacts = new RelationImpacts(-0.1, -0.02, -0.03, 0.01);
            var bands = new List<StabilityBand> { new StabilityBand("netral", -1.0) };
            var starts = new RelationStarts(pairs, new RelationStart(0.1, 0.1));
            var rules = new RelationRules(impacts, new RelationTuning(0.0, 0.0, 0.3, 0.3), bands, starts);
            return new RelationBook(rules, ActiveFour);
        }
    }
}
