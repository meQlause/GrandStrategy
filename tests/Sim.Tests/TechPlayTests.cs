using System.Linq;
using GS.Data;
using GS.Research;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class TechPlayTests
    {
        private const string Home = "idn";
        private const string Goal = "reaktor_modular";

        private Simulation _sim = null!;

        private TechState State => _sim.Tech!.State(Home);

        [OneTimeSetUp]
        public void Play()
        {
            _sim = DollarFixture.Run(DollarFixture.Content(), 1);
            _sim.Player.SetResearchFocus(Home, "energi", TechFocus.Main);
            _sim.Player.SetResearchFocus(Home, "darat", TechFocus.Low);
            _sim.Player.SetResearchGoal(Home, Goal);
            _sim.Player.SetResearchDesign(Home, Goal, 1);
            _sim.RunWeeks(50);
        }

        [Test]
        public void OrdersAreKeptAndUnknownOnesRefused()
        {
            TechBoard board = _sim.Tech!;
            Assert.That(State.FocusOf(board.Tree.BranchIndex("energi")), Is.EqualTo(TechFocus.Main));
            Assert.That(State.Goal, Is.EqualTo(board.IndexOf(Goal)));
            Assert.That(State.DesignOf(board.IndexOf(Goal)), Is.EqualTo(1));
            Assert.That(_sim.Player.SetResearchFocus(Home, "nothing", TechFocus.Main), Is.False);
            Assert.That(_sim.Player.SetResearchDesign(Home, "nothing", 0), Is.False);
        }

        [Test]
        public void TheComputerReviewsFocusForEveryoneButThePlayer()
        {
            ContentSet content = DollarFixture.Content();
            ModelSet models = DollarFixture.Models(content);
            var ids = models.Countries.Select(item => item.CountryId).ToList();
            var research = new ResearchStep(content.Research!, ids, 7, content.Growth.Income);
            models.Research = research;
            research.SetPlayer(Home);
            DollarFixture.CloseBooks(models);
            for (int year = 2000; year < 2000 + content.Research!.Tech!.Rules.Focus.ReviewYears; year++)
            {
                TechFocusStep.Review(models.Countries, models, year);
            }

            string[] chosen = ids.Where(id => MainCount(research.State(id).Tech!, content) > 0).ToArray();
            Assert.That(chosen, Is.EquivalentTo(ids.Where(id => id != Home).ToArray()));
        }

        [Test]
        public void TheGoalLeadsBackToWhatIsBeingStudied()
        {
            TechBoard board = _sim.Tech!;
            var chain = board.GoalChain(Home);
            int target = State.Target(board.Tree.BranchIndex("energi"));
            Assert.That(chain.Contains(board.IndexOf(Goal)), Is.True);
            Assert.That(chain.Contains(target), Is.True);
            Assert.That(board.Status(Home, target), Is.EqualTo(TechStatus.Active));
            Assert.That(board.Status(Home, board.IndexOf(Goal)), Is.EqualTo(TechStatus.Locked));
            Assert.That(board.YearsLeft(Home, target), Is.GreaterThan(0.0));
        }

        [Test]
        public void ASavedGameKeepsItsResearch()
        {
            SaveState save = SaveState.FromJson(SaveService.Save(_sim).ToJson());
            Simulation loaded = SaveService.Load(DollarFixture.Content(), save);
            Assert.That(Known(loaded), Is.EqualTo(Known(_sim)));
            Assert.That(loaded.Tech!.State(Home).Goal, Is.EqualTo(State.Goal));
        }

        [Test]
        public void TheBoardShowsGainsAndADrawbackForEveryDesign()
        {
            TechBoard board = _sim.Tech!;
            int index = board.IndexOf(Goal);
            for (int direction = 0; direction < board.Tree.Nodes[index].Design.Directions.Count; direction++)
            {
                var gains = board.Gains(Home, index, direction);
                Assert.That(gains.Any(item => item.IsGood), Is.True);
                Assert.That(gains.Any(item => !item.IsGood), Is.True);
            }
        }

        [Test]
        public void ContentWithoutATreeKeepsTheOldBranches()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var sim = new Simulation(content, 3);
            sim.RunWeeks(8);
            Assert.That(sim.Tech, Is.Null);
            Assert.That(sim.Player.SetResearchGoal("ardenia", Goal), Is.False);
        }

        private static int MainCount(TechState state, ContentSet content) =>
            Enumerable
                .Range(0, content.Research!.Tech!.Branches.Count)
                .Count(branch => state.FocusOf(branch) == TechFocus.Main);

        private static string[] Known(Simulation sim) =>
            sim.Countries.SelectMany(country => Names(sim.Tech!, country.CountryId)).ToArray();

        private static string[] Names(TechBoard board, string countryId) =>
            board
                .Tree.Nodes.Where(node => board.State(countryId).Knows(node.Index))
                .Select(node => countryId + ":" + node.TechId)
                .ToArray();
    }
}
