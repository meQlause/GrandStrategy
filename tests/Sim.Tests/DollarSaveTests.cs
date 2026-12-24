using System.Linq;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class DollarSaveTests
    {
        private const long Weeks = 60;

        [Test]
        public void TheSameSeedGivesTheSameDollars()
        {
            ContentSet content = DollarFixture.Content();
            double[] first = Read(DollarFixture.Run(content, Weeks), content);
            double[] second = Read(DollarFixture.Run(DollarFixture.Content(), Weeks), content);
            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void ASavedGameLoadsWithTheSameDollars()
        {
            ContentSet content = DollarFixture.Content();
            Simulation sim = DollarFixture.Run(content, Weeks);
            SaveState save = SaveState.FromJson(SaveService.Save(sim).ToJson());
            Simulation loaded = SaveService.Load(DollarFixture.Content(), save);
            Assert.That(Read(loaded, content), Is.EqualTo(Read(sim, content)));
        }

        [Test]
        public void ContentWithoutDollarFilesKeepsGameUnits()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Assert.That(content.Dollars.IsActive, Is.False);
            Assert.That(content.Growth.IsActive, Is.False);
            var sim = new Simulation(content, 7);
            sim.RunWeeks(1);
            Assert.That(sim.Dollars.Now(sim.Countries[0].CountryId, 30.0), Is.EqualTo(30.0));
        }

        private static double[] Read(Simulation sim, ContentSet content) =>
            content.Dollars.StartGdp.Keys.Select(id => sim.Dollars.Now(id, 1.0)).ToArray();
    }
}
