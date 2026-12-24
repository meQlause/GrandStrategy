using System;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class GrowthStepTests
    {
        [Test]
        public void TheRateIsTheSumOfItsPartsWithinTheBounds()
        {
            ContentSet content = DollarFixture.Content();
            Simulation sim = DollarFixture.Run(content, 3L * TickScheduler.WeeksPerYear);
            GrowthShocks limits = content.Growth.Shocks;
            foreach (string id in content.Dollars.StartGdp.Keys)
            {
                GrowthReading reading = sim.Dollars.Growth(id);
                double sum = Math.Clamp(reading.Factors.Sum(item => item.Impact), limits.Min, limits.Max);
                Assert.That(reading.Rate, Is.EqualTo(sum).Within(1e-9), id);
                Assert.That(reading.Rate, Is.InRange(limits.Min, limits.Max), id);
            }
        }

        [Test]
        public void WarSlowsGrowth()
        {
            ContentSet content = DollarFixture.Content();
            ModelSet calm = DollarFixture.Models(content);
            ModelSet fighting = DollarFixture.Models(content);
            DollarFixture.CloseBooks(calm);
            DollarFixture.CloseBooks(fighting);
            fighting.War.Book.Open("idn", "jpn", TickScheduler.StartYear);
            calm.Growth.CloseYear(calm.Countries, calm);
            fighting.Growth.CloseYear(fighting.Countries, fighting);

            double expected = calm.Growth.Read("idn").Rate - content.Growth.Shocks.War;
            Assert.That(fighting.Growth.Read("idn").Rate, Is.EqualTo(expected).Within(1e-9));
        }
    }
}
