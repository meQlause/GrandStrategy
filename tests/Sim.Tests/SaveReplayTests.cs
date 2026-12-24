using System.Linq;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class SaveReplayTests
    {
        private const string Player = "ardenia";
        private const long Weeks = 60;

        [Test]
        public void SavingAgainAfterLoadingKeepsEveryOrder()
        {
            SaveState first = Reread(SaveService.Save(Played(ContentLoader.Load(DataDirectory.Find()))));
            Simulation loaded = SaveService.Load(ContentLoader.Load(DataDirectory.Find()), first);
            SaveState second = Reread(SaveService.Save(loaded));
            Assert.That(first.Commands, Is.Not.Empty);
            Assert.That(second.Commands.Select(Describe), Is.EqualTo(first.Commands.Select(Describe)));
            Assert.That(second.Week, Is.EqualTo(first.Week));
        }

        [Test]
        public void LoadingWithTheContentOfARunningGameRebuildsTheSameWorld()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Simulation played = Played(content);
            Simulation loaded = SaveService.Load(content, SaveService.Save(played));
            Assert.That(Stocks(loaded, content), Is.EqualTo(Stocks(played, content)));
        }

        [Test]
        public void RunningAGameLeavesItsContentUntouched()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            double[] before = content.Stocks.Select(stock => content.Countries[0].Ledger.Get(stock.StockId)).ToArray();
            Played(content);
            double[] after = content.Stocks.Select(stock => content.Countries[0].Ledger.Get(stock.StockId)).ToArray();
            Assert.That(after, Is.EqualTo(before));
        }

        private static Simulation Played(ContentSet content)
        {
            var sim = new Simulation(content, 11);
            sim.SetPlayerCountry(Player);
            sim.Player.SetAutomation(Player, AdvisorDomain.Economy, false);
            sim.RunWeeks(Weeks);
            sim.Choices.HoldEvents(true);
            sim.RunWeeks(Weeks);
            return sim;
        }

        private static SaveState Reread(SaveState save) => SaveState.FromJson(save.ToJson());

        private static string Describe(PlayerCommand command) =>
            string.Join("/", command.Week, command.Kind, command.CountryId, command.Tier, command.Flag);

        private static double[] Stocks(Simulation sim, ContentSet content) =>
            sim.Countries.SelectMany(item => content.Stocks.Select(stock => item.Ledger.Get(stock.StockId))).ToArray();
    }
}
