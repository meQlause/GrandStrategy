using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class DiplomacyCandidatesTests
    {
        private static readonly string[] FourIds = { "ardenia", "bumira", "cyrenex", "delta" };
        private static readonly string[] ThreeIds = { "ardenia", "bumira", "cyrenex" };

        [Test]
        public void ProposesAndBreaksBilateralPactsRespectingRelationCapsAndCooldown()
        {
            BilateralRules rules = new BilateralRules(1, 2, 2, 2)
                .WithThresholds(0.2, 0.0)
                .WithCosts(1.0, 0.8, 0.6, 0.4)
                .WithTradeEffects(0.4, 0.5, 0.004);
            var book = new DiplomacyBook(rules);
            book.AddTradePact("ardenia", "bumira");
            book.MarkCooldown("ardenia", "delta", 2005);

            var pairs = new Dictionary<string, RelationStart>
            {
                { "ardenia>cyrenex", new RelationStart(0.3, 0.3) },
                { "cyrenex>ardenia", new RelationStart(0.3, 0.3) },
                { "ardenia>delta", new RelationStart(0.4, 0.4) },
                { "delta>ardenia", new RelationStart(0.4, 0.4) },
                { "ardenia>bumira", new RelationStart(-0.2, -0.2) },
                { "bumira>ardenia", new RelationStart(-0.2, -0.2) },
            };
            var context = new DiplomacyContext(book, Relations(pairs), "ardenia", 2006);

            IReadOnlyList<Candidate> built = DiplomacyCandidates.Build(context, FourIds, 1.5);
            var moves = built.Where(item => item.Label.Kind == CandidateKind.Diplomacy).ToList();

            Assert.That(moves.Any(item => Match(item, DiplomacyMoveKind.BreakTradePact, "bumira", 0.6)), Is.True);
            Assert.That(moves.Any(item => Match(item, DiplomacyMoveKind.ProposeAlliance, "cyrenex", 1.5)), Is.True);
            Assert.That(moves.Any(item => Match(item, DiplomacyMoveKind.ProposeTradePact, "cyrenex", 0.9)), Is.True);
            Assert.That(moves.Any(item => item.Edit.Diplomacy!.TargetId == "delta"), Is.False);
            Assert.That(moves.Any(item => Match(item, DiplomacyMoveKind.ProposeAlliance, "bumira", 1.5)), Is.False);
        }

        [Test]
        public void MaxAllianceCapBlocksNewAllianceProposalsAndPreservesBreak()
        {
            BilateralRules rules = new BilateralRules(1, 1, 2, 2)
                .WithThresholds(0.0, 0.0)
                .WithCosts(1.0, 0.8, 0.6, 0.4)
                .WithTradeEffects(0.4, 0.5, 0.004);
            var book = new DiplomacyBook(rules);
            book.AddAlliance("ardenia", "bumira");

            var relations = Relations(new Dictionary<string, RelationStart>());
            var context = new DiplomacyContext(book, relations, "ardenia", 2005);
            IReadOnlyList<Candidate> built = DiplomacyCandidates.Build(context, ThreeIds, 1.0);
            var moves = built.Where(item => item.Label.Kind == CandidateKind.Diplomacy).ToList();

            Assert.That(moves.Any(item => Match(item, DiplomacyMoveKind.BreakAlliance, "bumira", 0.8)), Is.True);
            Assert.That(moves.Any(item => item.Edit.Diplomacy!.Kind == DiplomacyMoveKind.ProposeAlliance), Is.False);
            var extra = new DiplomacyMove(DiplomacyMoveKind.ProposeAlliance, "cyrenex", "tag");
            Assert.That(extra.ExtraId, Is.EqualTo("tag"));
        }

        private static bool Match(Candidate item, DiplomacyMoveKind kind, string targetId, double cost)
        {
            DiplomacyMove? move = item.Edit.Diplomacy;
            return move != null
                && move.Kind == kind
                && move.TargetId == targetId
                && System.Math.Abs(item.Cost - cost) < 1e-9;
        }

        private static RelationBook Relations(Dictionary<string, RelationStart> pairs)
        {
            var impacts = new RelationImpacts(-0.1, -0.02, -0.03, 0.01);
            var bands = new List<StabilityBand> { new StabilityBand("netral", -1.0) };
            var starts = new RelationStarts(pairs, new RelationStart(0.0, 0.0));
            var rules = new RelationRules(impacts, new RelationTuning(0.0, 0.0, 0.3, 0.3), bands, starts);
            return new RelationBook(rules, FourIds);
        }
    }
}
