using System.Linq;
using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Research
{
    [TestFixture]
    public sealed class TechGainTests
    {
        private TechEngine _engine = null!;
        private TechContent _content = null!;

        [SetUp]
        public void Begin()
        {
            _content = TechFixture.Content();
            _engine = TechFixture.Engine(_content);
        }

        [Test]
        public void EachDesignTradesOneChannelForAnother()
        {
            ResearchState fast = Built(0);
            ResearchState safe = Built(1);
            Assert.That(Value(fast, 0), Is.GreaterThan(Value(safe, 0)));
            Assert.That(Value(fast, 1), Is.LessThan(0.0));
            Assert.That(Value(safe, 1), Is.GreaterThan(0.0));
        }

        [Test]
        public void MorePointsNeverPassTheLimit()
        {
            var curve = new TechCurve(0.01, 0.5, 0.3);
            Assert.That(curve.Value(1.0), Is.EqualTo(0.01).Within(0.001));
            Assert.That(curve.Value(100000.0), Is.LessThanOrEqualTo(0.5));
            Assert.That(curve.Value(-100000.0), Is.GreaterThanOrEqualTo(-0.3));
        }

        [Test]
        public void StartingTechsComeFromIncomeOrGroup()
        {
            var starter = new TechStarter(_engine, _content);
            Assert.That(Started(starter, "aaa", 0.0), Is.EqualTo(1));
            Assert.That(Started(starter, "bbb", 6000.0), Is.EqualTo(1));
            Assert.That(Started(starter, "bbb", 10.0), Is.EqualTo(0));
        }

        [Test]
        public void AnHeirKeepsTheEarliestPartOfWhatItsParentKnew()
        {
            ResearchState parent = TechFixture.Holder(_engine, "aaa");
            TechFixture.Run(_engine, parent, 360);
            ResearchState child = TechFixture.Holder(_engine, "bbb");
            new TechStarter(_engine, _content).Inherit(child, parent, 0.5);
            Assert.That(child.Tech!.KnownCount, Is.EqualTo(parent.Tech!.KnownCount / 2));
            var known = Enumerable.Range(0, parent.Tech.Size).Where(child.Tech.Knows);
            Assert.That(known.All(parent.Tech.Knows), Is.True);
        }

        [Test]
        public void ADeadEndGivesNothing()
        {
            TechEngine risky = TechFixture.Engine(TechFixture.Content(1.0));
            TechNode dead = risky.Tree.Nodes.First(node => node.Definition.IsDeadEnd);
            ResearchState holder = TechFixture.Holder(risky, "aaa");
            risky.Learn(holder, dead.Index, 0);
            Assert.That(risky.Gains.Value(holder.Tech!, 0), Is.EqualTo(0.0));
            Assert.That(TechSet.From(risky.Tree, holder.Tech!).Knows(dead.TechId), Is.False);
        }

        private int Started(TechStarter starter, string countryId, double income)
        {
            ResearchState holder = TechFixture.Holder(_engine, countryId);
            starter.Begin(holder, countryId, income);
            return holder.Tech!.KnownCount;
        }

        private ResearchState Built(int direction)
        {
            ResearchState holder = TechFixture.Holder(_engine, "aaa");
            _engine.Learn(holder, _engine.Tree.IndexOf("mill"), direction);
            return holder;
        }

        private double Value(ResearchState holder, int channel) => _engine.Gains.Value(holder.Tech!, channel);
    }
}
