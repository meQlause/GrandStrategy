using System.Diagnostics;
using System.IO;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class World2000ScaleTests
    {
        [Test]
        public void World2000FullDatasetLoadsAndReportsTimingBreakdown()
        {
            string dir = Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", "data_world2000"));
            if (!Directory.Exists(dir))
            {
                Assert.Ignore("data_world2000 not generated");
            }

            ContentSet content = ContentLoader.Load(dir);
            (long w51, long yr1, long yr2) = Measure(content, false);
            (long noAi51, long noAiY1, long noAiY2) = Measure(content, true);
            double avg = (w51 + yr1 + yr2) / 104.0;
            double noAiAvg = (noAi51 + noAiY1 + noAiY2) / 104.0;
            TestContext.Progress.WriteLine($"Full: 51w={w51}ms CloseY1={yr1}ms Y2={yr2}ms Avg={avg:F2}ms/wk");
            string noAi = $"NoAI: 51w={noAi51}ms CloseY1={noAiY1}ms Y2={noAiY2}ms Avg={noAiAvg:F2}ms/wk";
            TestContext.Progress.WriteLine(noAi);
            Assert.That(content.Countries.Count, Is.EqualTo(192));
        }

        private static (long W51, long CloseY1, long Year2) Measure(ContentSet content, bool skipAi)
        {
            var sim = skipAi ? new Simulation(content, 1, _ => new SilentSource()) : new Simulation(content, 1);
            var watch = Stopwatch.StartNew();
            sim.RunWeeks(51);
            long w51 = watch.ElapsedMilliseconds;
            watch.Restart();
            sim.RunWeeks(1);
            long close1 = watch.ElapsedMilliseconds;
            watch.Restart();
            sim.RunWeeks(52);
            long year2 = watch.ElapsedMilliseconds;
            return (w51, close1, year2);
        }
    }
}
