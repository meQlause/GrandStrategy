using System.IO;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class StartRelationDriftTests
    {
        [Test]
        public void StartRelationsKeepTheirSignAfterThreeYears()
        {
            string dir = Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", "world2000"));
            var sim = new Simulation(ContentLoader.Load(dir), 1);
            sim.RunWeeks(156);
            Assert.That(sim.Relations.Get("usa", "gbr"), Is.GreaterThan(0.35));
            Assert.That(sim.Relations.Get("idn", "mys"), Is.GreaterThan(0.35));
            Assert.That(sim.Relations.Get("ind", "pak"), Is.LessThan(-0.15));
            Assert.That(sim.Relations.Get("isr", "syr"), Is.LessThan(-0.5));
        }
    }
}
