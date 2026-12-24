using System.Linq;
using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Research
{
    [TestFixture]
    public sealed class TechTreeTests
    {
        [Test]
        public void TheSameSeedDrawsTheSameTree()
        {
            string[] first = Shape(Build(9));
            Assert.That(Shape(Build(9)), Is.EqualTo(first));
        }

        [Test]
        public void AnotherSeedDrawsAnotherFuture()
        {
            Assert.That(Shape(Build(9)), Is.Not.EqualTo(Shape(Build(10))));
        }

        [Test]
        public void TheKnownPartOfTheTreeIsTheSameForEverySeed()
        {
            string[] first = Build(1).Nodes.Where(node => node.Year < 2100.0).Select(node => node.TechId).ToArray();
            string[] second = Build(2).Nodes.Where(node => node.Year < 2100.0).Select(node => node.TechId).ToArray();
            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void EveryTechComesAfterWhatItNeeds()
        {
            TechTree tree = Build(4);
            bool isOrdered = tree.Nodes.All(node => node.Needs.All(group => group.All(need => need < node.Index)));
            Assert.That(isOrdered, Is.True);
        }

        [Test]
        public void LaterTechsStillHaveSomethingToFindNearTheEnd()
        {
            Assert.That(Build(4).Nodes.Max(node => node.Year), Is.GreaterThan(2200.0));
        }

        [Test]
        public void ASetRemembersWhatWasKnownWhenItWasTaken()
        {
            TechEngine engine = TechFixture.Engine(TechFixture.Content());
            ResearchState holder = TechFixture.Holder(engine, "aaa");
            engine.Learn(holder, engine.Tree.IndexOf("mill"), 0);
            TechSet taken = TechSet.From(engine.Tree, holder.Tech!);
            engine.Learn(holder, engine.Tree.IndexOf("steam"), 0);
            Assert.That(taken.Knows("mill"), Is.True);
            Assert.That(taken.Knows("steam"), Is.False);
            Assert.That(taken.Knows("nothing"), Is.False);
            Assert.That(taken.Count, Is.EqualTo(1));
            Assert.That(TechSet.Empty.Knows("mill"), Is.False);
        }

        private static TechTree Build(long seed) => TechTreeBuilder.Build(TechFixture.Content(0.5), seed);

        private static string[] Shape(TechTree tree) =>
            tree.Nodes.Select(node => $"{node.TechId}@{node.Year:F3}{node.Definition.IsDeadEnd}").ToArray();
    }
}
