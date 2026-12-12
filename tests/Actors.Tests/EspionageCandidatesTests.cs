using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class EspionageCandidatesTests
    {
        private static readonly string[] FiveIds = { "ardenia", "bumira", "cyrenex", "delta", "elora" };
        private static readonly string[] ExpectedDelta = { "delta" };

        [Test]
        public void ExcludesBilateralAndOrgAlliesRespectsMaxTargetsCooldownAndMoneyCost()
        {
            DiplomacyBook book = NewBook(maxTargets: 2);
            book.AddAlliance("ardenia", "bumira");
            book.Organizations.Create("ardenia", "cyrenex", "aliansi_militer", 2002);
            book.MarkEspionageCooldown("ardenia", "delta", 2005);

            var pairs = new Dictionary<string, RelationStart>
            {
                { "ardenia>elora", new RelationStart(-0.2, -0.2) },
                { "elora>ardenia", new RelationStart(-0.2, -0.2) },
            };
            var context = new DiplomacyContext(book, Relations(pairs), "ardenia", 2006);

            IReadOnlyList<Candidate> built = EspionageCandidates.Build(context, FiveIds, 1.5, 30.0);
            var moves = built.Where(item => item.Label.Kind == CandidateKind.Espionage).ToList();

            Assert.That(moves, Has.Count.EqualTo(2));
            Assert.That(moves.All(item => item.Edit.Diplomacy!.TargetId == "elora"), Is.True);
            Assert.That(moves.Any(item => item.Edit.Diplomacy!.ExtraId == "curi_teknologi"), Is.True);
            Assert.That(moves.Any(item => item.Edit.Diplomacy!.ExtraId == "propaganda"), Is.True);
            Assert.That(moves.Any(item => item.Edit.Diplomacy!.ExtraId == "sabotase"), Is.False);
            double propagandaCost = moves.First(item => item.Edit.Diplomacy!.ExtraId == "propaganda").Cost;
            Assert.That(propagandaCost, Is.EqualTo(1.2).Within(1e-9));
        }

        [Test]
        public void OrdersRivalsFirstByMaxTargetsAndReturnsKeepWhenUnaffordable()
        {
            DiplomacyBook book = NewBook(maxTargets: 1);
            var pairs = new Dictionary<string, RelationStart>
            {
                { "ardenia>bumira", new RelationStart(0.4, 0.4) },
                { "bumira>ardenia", new RelationStart(0.4, 0.4) },
                { "ardenia>delta", new RelationStart(-0.5, -0.5) },
                { "delta>ardenia", new RelationStart(-0.5, -0.5) },
            };
            var context = new DiplomacyContext(book, Relations(pairs), "ardenia", 2006);

            IReadOnlyList<Candidate> limited = EspionageCandidates.Build(context, FiveIds, 1.0, 50.0);
            var targets = limited
                .Where(item => item.Label.Kind == CandidateKind.Espionage)
                .Select(item => item.Edit.Diplomacy!.TargetId)
                .Distinct()
                .ToList();
            Assert.That(targets, Is.EqualTo(ExpectedDelta));

            IReadOnlyList<Candidate> broke = EspionageCandidates.Build(context, FiveIds, 1.0, 5.0);
            Assert.That(broke, Has.Count.EqualTo(1));
            Assert.That(broke[0].Label.Kind, Is.EqualTo(CandidateKind.Keep));
        }

        private static DiplomacyBook NewBook(int maxTargets)
        {
            var ally = new OrganizationTypeRule("aliansi_militer", 2, 4, 0.1)
                .WithCosts(1.2, 0.6, 0.7)
                .WithEffects(true, 0.0, 0.0, 0.0);
            var orgRules = new OrganizationRules(4, 2, 2, new[] { ally });
            var ops = new[]
            {
                new EspionageOperationRule("curi_teknologi", 1.0, 30.0, 0.45),
                new EspionageOperationRule("sabotase", 1.2, 40.0, 0.40),
                new EspionageOperationRule("propaganda", 0.8, 20.0, 0.55),
            };
            var espionage = new EspionageRules(2, maxTargets, "kecerdasan_buatan", "reputasi").WithOperations(ops);
            var rules = new DiplomacyRules(BilateralRules.None, BalancingRules.None).WithSystems(orgRules, espionage);
            return new DiplomacyBook(rules);
        }

        private static RelationBook Relations(Dictionary<string, RelationStart> pairs)
        {
            var impacts = new RelationImpacts(-0.1, -0.02, -0.03, 0.01);
            var bands = new List<StabilityBand> { new StabilityBand("netral", -1.0) };
            var starts = new RelationStarts(pairs, new RelationStart(0.0, 0.0));
            var rules = new RelationRules(impacts, new RelationTuning(0.0, 0.0, 0.3, 0.3), bands, starts);
            return new RelationBook(rules, FiveIds);
        }
    }
}
