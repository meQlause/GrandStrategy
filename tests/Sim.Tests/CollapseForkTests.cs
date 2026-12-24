using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class CollapseForkTests
    {
        private const string Parent = "bumira";
        private const int Year = 2040;

        private ContentSet _content = null!;
        private ModelSet _models = null!;
        private Breakaway _breakaway = null!;
        private CollapseStep _collapse = null!;

        [SetUp]
        public void Build()
        {
            _content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = _content.World;
            var finance = new FinanceModel(world.Economy.Finance, _content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            _models = new ModelSet(_content, society, finance, new TierRunner(_content));
            _breakaway = new Breakaway(_models, 1, _models.RegisterChild, null);
            _collapse = new CollapseStep(_models, _breakaway);
        }

        [TestCase(12)]
        [TestCase(14)]
        public void ACollapsingStateIsCopiedWithItsWarningAndItsRebels(int months)
        {
            Ruin(_models, _collapse, months);
            RunBoth();
        }

        [Test]
        public void AFightForTheCapitalIsCopied()
        {
            foreach (string id in _models.War.Map.OwnedBy(Parent).Skip(1).ToList())
            {
                _models.War.Map.Annex(id, "ardenia");
            }

            Ruin(_models, _collapse, 14);
            Assert.That(_collapse.Read(Parent).IsCapitalFight, Is.True);
            RunBoth();
        }

        private static void Ruin(ModelSet models, CollapseStep collapse, int months)
        {
            for (int month = 0; month < months; month++)
            {
                models.Arrears.Set(Parent, 1.0);
                models.Society.ResetStability(Parent, 0.1);
                collapse.Month(Year);
            }
        }

        private static IEnumerable<string> Difference(IReadOnlyList<string> before, IReadOnlyList<string> after) =>
            before
                .Zip(after, (left, right) => left == right ? string.Empty : left + " / " + right)
                .Append(before.Count == after.Count ? string.Empty : "size")
                .Where(line => line.Length > 0)
                .Take(3);

        private void RunBoth()
        {
            var map = new ForkMap();
            ModelSet models = map.Fork(_models);
            CollapseStep collapse = map.Fork(_collapse);
            map.Fork(_breakaway).Connect(models.RegisterChild, null);
            IReadOnlyList<string> before = Print(_models, _collapse);
            Assert.That(Difference(before, Print(models, collapse)), Is.Empty);
            Ruin(models, collapse, 6);
            Assert.That(Difference(before, Print(_models, _collapse)), Is.Empty);
            Ruin(_models, _collapse, 6);
            Assert.That(Difference(Print(models, collapse), Print(_models, _collapse)), Is.Empty);
        }

        private IReadOnlyList<string> Print(ModelSet models, CollapseStep collapse)
        {
            var graph = new ObjectGraph(new ObjectGraph(null, _content), models, collapse);
            return new WorldPrint(graph, graph.Items, new HashSet<string> { "ModifierSet._resolved" }).Lines;
        }
    }
}
