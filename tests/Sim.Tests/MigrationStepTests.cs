using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using GS.Trade;
using NUnit.Framework;
using Levels = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class MigrationStepTests
    {
        private static readonly MigrationLevel Closed = new MigrationLevel("tertutup", 0.0, 0.0);
        private static readonly MigrationLevel Open = new MigrationLevel("terbuka", 0.02, 0.0);

        [Test]
        public void ABorderThatIsClosedSendsEveryEmigrantBackHome()
        {
            List<MigrationNode> nodes = World(Closed, Closed);
            IReadOnlyList<MigrationFlow> flows = Run(nodes);
            Assert.That(flows, Is.Empty);
            Assert.That(nodes[0].Ledger.Get("pekerja"), Is.EqualTo(10000.0).Within(1e-6));
        }

        [Test]
        public void NobodyVanishesWhateverTheCapAndTheWorldPopulationIsConserved()
        {
            foreach (MigrationLevel level in new[] { Closed, Open, new MigrationLevel("kecil", 0.0001, 3.0) })
            {
                List<MigrationNode> nodes = World(level, level);
                double before = nodes.Sum(node => node.Ledger.Get("pekerja"));
                Run(nodes);
                Assert.That(nodes.Sum(node => node.Ledger.Get("pekerja")), Is.EqualTo(before).Within(1e-6));
            }
        }

        [Test]
        public void AnOpenRichNeighbourReceivesPeopleUpToItsCapAndTheOriginLoosesThem()
        {
            List<MigrationNode> nodes = World(Closed, Open);
            IReadOnlyList<MigrationFlow> flows = Run(nodes);
            double moved = flows.Sum(flow => flow.People);
            Assert.That(moved, Is.GreaterThan(0.0));
            Assert.That(moved, Is.LessThanOrEqualTo((0.02 * 2000.0) + 1e-6));
            Assert.That(nodes[1].Ledger.Get("pekerja"), Is.EqualTo(2000.0 + moved).Within(1e-6));
            Assert.That(nodes[1].Ledger.Get("pendatang"), Is.EqualTo(moved).Within(1e-6));
            Assert.That(flows.All(flow => flow.Origin == nodes[0].CountryId), Is.True);
        }

        [Test]
        public void EmigrantsCarryAShareOfTheEducationStockAcrossTheBorder()
        {
            List<MigrationNode> nodes = World(Closed, Open);
            double before = nodes[0].Ledger.Get("pendidikan");
            double moved = Run(nodes).Sum(flow => flow.People);
            double lost = before - nodes[0].Ledger.Get("pendidikan");
            Assert.That(lost, Is.GreaterThan(0.0));
            Assert.That(lost / before, Is.EqualTo(moved / 10000.0).Within(0.3 * moved / 10000.0));
            Assert.That(nodes[1].Ledger.Get("pendidikan"), Is.EqualTo(4000.0 + lost).Within(1e-6));
        }

        private static IReadOnlyList<MigrationFlow> Run(List<MigrationNode> nodes)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var step = new MigrationStep(content.World.Population);
            var trade = new TradeWorld(Setup(content), content.Countries);
            return step.Run(nodes, trade);
        }

        private static TradeSetup Setup(ContentSet content)
        {
            WorldRules world = content.World;
            MoneyBook money = world.Economy.Finance.Rules.Money;
            return new TradeSetup(world.Economy.Trade, world.Population, content.Recipes, money);
        }

        private static List<MigrationNode> World(MigrationLevel origin, MigrationLevel target)
        {
            return new List<MigrationNode>
            {
                Node("bumira", 10000.0, Levels(0.2, 0.3), origin),
                Node("cyrenex", 2000.0, Levels(2.0, 0.7), target),
            };
        }

        private static MigrationNode Node(string id, double people, Levels levels, MigrationLevel policy)
        {
            var ledger = new StockLedger();
            ledger.Add("pekerja", people);
            ledger.Add("pendidikan", people * 2.0);
            return new MigrationNode(id, ledger, levels, policy);
        }

        private static Levels Levels(double standard, double stability)
        {
            return new Dictionary<string, double>
            {
                { SocietyKeys.LivingStandard, standard },
                { SocietyKeys.Stability, stability },
                { SocietyKeys.Jobs, 1.0 },
            };
        }
    }
}
