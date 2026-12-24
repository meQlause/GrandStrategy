using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Data;
using GS.Events;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class WorldForkTests
    {
        private const string Player = "idn";
        private const long Weeks = 60;

        private static readonly HashSet<string> NeverWrittenAfterBirth = new HashSet<string>
        {
            "ActorEvent",
            "DemandBasis._perCapita",
            "EventReach._provinceIds",
            "EventReach._provinceSet",
            "FinanceModel._monthly",
            "FinanceModel._primaryNeeds",
            "FinanceReading",
            "HistoryBook._stockIds",
            "HistoryCohort._stockIds",
            "IdentityProfile._ethnicity",
            "IdentityProfile._religion",
            "MarketContext._banKeys",
            "MarketContext._reserveKeys",
            "MarketContext._tariffKeys",
            "MigrationFlow",
            "PlayerCommand",
            "PlayerCommand.Steps",
            "PolicyEdit",
            "PolicyLevels",
            "PriceSupport._parts",
            "ProvinceLife._identities",
            "ProvinceLife._initial",
            "ProvinceLifeReading",
            "RelationBook._baselines",
            "RelationBook._before",
            "RelationBook._start",
            "RelationTally",
            "RelationTally._causes",
            "TerritoryMap._home",
            "TerritoryMap._index",
            "TerritoryMap._order",
            "TerritoryMap._provinces",
            "TerritoryMap._seaZones",
            "TierRunner._aiTargets",
            "TierRunner._byTier",
            "TierRunner._decay",
            "TierRunner._scaledIds",
            "TradeSetup",
            "TroubleReading",
        };

        private static readonly HashSet<string> ReadOnlyByKey = new HashSet<string> { "ModifierSet._resolved" };

        private ObjectGraph _rules = null!;
        private Simulation _world = null!;

        [OneTimeSetUp]
        public void StartWorld()
        {
            string folder = Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", "world2000"));
            ContentSet content = ContentLoader.Load(folder);
            EventCatalog catalog = EventLoader.Load(folder, content);
            _rules = new ObjectGraph(null, content, catalog);
            _world = new Simulation(content, 5, null, catalog);
            _world.SetPlayerCountry(Player);
            _world.Choices.HoldEvents(true);
            _world.RunWeeks(Weeks);
        }

        [Test]
        public void AForkSharesNothingThatCanStillChange()
        {
            var original = new ObjectGraph(_rules, _world);
            var fork = new ObjectGraph(_rules, _world.Fork());
            var problems = Shared(original, fork).SelectMany(item => Problems(item, original, fork));
            Assert.That(problems.Distinct().OrderBy(line => line, StringComparer.Ordinal), Is.Empty);
        }

        [Test]
        public void SharedPartsStayExactlyAsTheyWereWhileTheWorldRunsOn()
        {
            Simulation world = _world.Fork();
            var original = new ObjectGraph(_rules, world);
            var shared = Shared(original, new ObjectGraph(_rules, world.Fork())).ToList();
            IReadOnlyList<string> before = new WorldPrint(original, shared, ReadOnlyByKey).Lines;
            world.RunWeeks(Weeks);
            Assert.That(shared, Is.Not.Empty);
            Assert.That(Difference(before, new WorldPrint(original, shared, ReadOnlyByKey).Lines), Is.Empty);
        }

        [Test]
        public void RunningTheForkLeavesTheOriginalUntouchedAndBothReachTheSameWorld()
        {
            Simulation world = _world.Fork();
            IReadOnlyList<string> before = Print(world);
            Simulation fork = world.Fork();
            fork.RunWeeks(Weeks);
            Assert.That(Difference(before, Print(world)), Is.Empty);
            world.RunWeeks(Weeks);
            Assert.That(Difference(Print(fork), Print(world)), Is.Empty);
        }

        private static IEnumerable<object> Shared(ObjectGraph original, ObjectGraph fork) =>
            original.Items.Where(item => fork.Has(item) && item is not Delegate);

        private static IEnumerable<string> Problems(object item, ObjectGraph original, ObjectGraph fork)
        {
            Type type = item.GetType();
            var names = TypeShape.IsCollection(type)
                ? original.WritersOf(item).Concat(fork.WritersOf(item))
                : TypeShape.FieldsOf(type).Where(field => !field.IsInitOnly).Select(_ => type.Name);
            return names.Where(name => !NeverWrittenAfterBirth.Contains(name));
        }

        private static IEnumerable<string> Difference(IReadOnlyList<string> before, IReadOnlyList<string> after) =>
            before
                .Zip(after, (left, right) => (Left: left, Right: right))
                .Where(pair => pair.Left != pair.Right)
                .Select(pair => pair.Left + " / " + pair.Right)
                .Concat(before.Count == after.Count ? Enumerable.Empty<string>() : Enumerable.Repeat("size", 1))
                .Take(3);

        private IReadOnlyList<string> Print(Simulation world)
        {
            var graph = new ObjectGraph(_rules, world);
            return new WorldPrint(graph, graph.Items, ReadOnlyByKey).Lines;
        }
    }
}
