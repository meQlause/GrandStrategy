using System.Threading.Tasks;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class BackgroundStepTests
    {
        [Test]
        public void WeeksRunOnWorkerThreadsMatchWeeksRunDirectly()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var direct = new Simulation(content, 4);
            var background = new Simulation(content, 4);
            for (int week = 0; week < 3 * TickScheduler.WeeksPerYear; week++)
            {
                direct.RunWeeks(1);
                Task.Run(() => background.RunWeeks(1)).GetAwaiter().GetResult();
            }

            Assert.That(background.CurrentWeek, Is.EqualTo(direct.CurrentWeek));
            for (int index = 0; index < direct.Countries.Count; index++)
            {
                StockLedger expected = direct.Countries[index].Ledger;
                StockLedger actual = background.Countries[index].Ledger;
                Assert.That(actual.Get("uang"), Is.EqualTo(expected.Get("uang")));
                Assert.That(actual.Get("pekerja"), Is.EqualTo(expected.Get("pekerja")));
            }
        }
    }
}
