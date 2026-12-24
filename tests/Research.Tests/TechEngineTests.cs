using GS.Research;
using NUnit.Framework;

namespace GS.Tests.Research
{
    [TestFixture]
    public sealed class TechEngineTests
    {
        private const int Lifetime = 360;

        private TechEngine _engine = null!;
        private ResearchState _holder = null!;

        private TechState State => _holder.Tech!;

        [SetUp]
        public void Begin()
        {
            _engine = TechFixture.Engine(TechFixture.Content());
            _holder = TechFixture.Holder(_engine, "aaa");
        }

        [Test]
        public void ATechStaysClosedUntilItsNeedsAreKnown()
        {
            TechWorld world = TechFixture.World(_engine, _holder);
            Assert.That(_engine.IsOpen(State, Index("steam"), world), Is.False);
            _engine.Learn(_holder, Index("mill"), 0);
            Assert.That(_engine.IsOpen(State, Index("steam"), world), Is.True);
            Assert.That(_engine.IsOpen(State, Index("mill"), world), Is.False);
        }

        [Test]
        public void ResearchFindsTechsInBothBranches()
        {
            TechFixture.Run(_engine, _holder, Lifetime);
            Assert.That(State.Knows(Index("mill")), Is.True);
            Assert.That(State.Knows(Index("sword")), Is.True);
        }

        [Test]
        public void ATechFarAheadOfItsTimeCostsMore()
        {
            TechWorld world = TechFixture.World(_engine, _holder);
            double early = _engine.Price(_holder, Index("atom"), world, 2000.0);
            double ripe = _engine.Price(_holder, Index("atom"), world, 2020.0);
            Assert.That(early, Is.GreaterThan(ripe * 2.0));
        }

        [Test]
        public void MainFocusBringsABranchForwardAndTheOtherBack()
        {
            ResearchState plain = TechFixture.Holder(_engine, "aaa");
            _engine.SetFocus(State, TechFixture.Works, (int)TechFocus.Main);
            _engine.SetFocus(State, TechFixture.Arms, (int)TechFocus.Low);
            TechWorld world = TechFixture.World(_engine, _holder, plain);
            _engine.Step(_holder, 1.0, world, 2000.0);
            _engine.Step(plain, 1.0, world, 2000.0);
            Assert.That(State.Bank(0), Is.GreaterThan(plain.Tech!.Bank(0)));
            Assert.That(State.Bank(1), Is.LessThan(plain.Tech!.Bank(1)));
        }

        [Test]
        public void ABlockedMainBranchLendsItsTimeToWhatItNeeds()
        {
            foreach (string known in new[] { "mill", "sword" })
            {
                _engine.Learn(_holder, Index(known), 0);
            }

            _engine.SetFocus(State, TechFixture.Arms, (int)TechFocus.Main);
            _engine.Step(_holder, 1.0, TechFixture.World(_engine, _holder), 2008.0);
            Assert.That(State.Target(0), Is.EqualTo(Index("steam")));
            Assert.That(State.Target(1), Is.EqualTo(-1));
            Assert.That(State.Share(0), Is.EqualTo(2.0).Within(1e-9));
        }

        [Test]
        public void AGoalAsksForEverythingItStillNeeds()
        {
            _engine.Learn(_holder, Index("mill"), 0);
            Assert.That(_engine.SetGoal(State, Index("cannon")), Is.True);
            Assert.That(
                _engine.Chain(State),
                Is.EquivalentTo(new[] { Index("steam"), Index("sword"), Index("cannon") })
            );
            Assert.That(_engine.SetGoal(State, Index("mill")), Is.False);
        }

        [Test]
        public void AReachedGoalIsClearedAndRaisesItsOldLine()
        {
            _engine.SetGoal(State, Index("cannon"));
            _engine.Learn(_holder, Index("cannon"), 1);
            Assert.That(State.Goal, Is.EqualTo(-1));
            Assert.That(TestCatalog.Warhead.Tier(_holder), Is.EqualTo(1));
            Assert.That(_holder.Choices("warhead")[1], Is.EqualTo("heavy"));
        }

        [Test]
        public void ThePlannedDesignIsTheOneThatIsBuilt()
        {
            Assert.That(_engine.Plan(State, "mill", 1), Is.True);
            Assert.That(_engine.Plan(State, "mill", 7), Is.False);
            Assert.That(_engine.Plan(State, "nothing", 0), Is.False);
            TechFixture.Run(_engine, _holder, Lifetime);
            Assert.That(State.DesignOf(Index("mill")), Is.EqualTo(1));
        }

        [Test]
        public void ACopyDoesNotTouchTheOriginal()
        {
            ResearchState copy = _holder.Clone();
            _engine.Learn(copy, Index("mill"), 0);
            copy.Tech!.SetFocus(0, TechFocus.Main);
            Assert.That(State.Knows(Index("mill")), Is.False);
            Assert.That(State.FocusOf(0), Is.EqualTo(TechFocus.Normal));
        }

        private int Index(string techId) => _engine.Tree.IndexOf(techId);
    }
}
