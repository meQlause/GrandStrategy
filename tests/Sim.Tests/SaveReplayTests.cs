using System.Linq;
using GS.Core;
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
    }
}
