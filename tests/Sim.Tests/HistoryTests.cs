using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class HistoryTests
    {
        [Test]
        public void TheStatHistoryStaysBoundedWhileTheWorldRuns()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 1);
            simulation.RunWeeks(52 * 30);
            string stockId = content.Stocks[0].StockId;
            var samples = simulation.History(content.Countries[0].CountryId, stockId).ToList();
            HistoryRules rules = simulation.HistoryRules;
            int ceiling = rules.RecentWeeks + (rules.BucketYears * 52 / rules.BucketWeeks) + 30 + rules.BucketWeeks;
            Assert.That(samples.Count, Is.LessThanOrEqualTo(ceiling));
            Assert.That(samples.Count, Is.LessThan(52 * 30));
            Assert.That(samples.Select(item => item.Week), Is.Ordered);
        }
    }
}
