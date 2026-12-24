using System.Linq;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class DollarDeskTests
    {
        [Test]
        public void EveryCountryOpensAtItsRealOutput()
        {
            ContentSet content = DollarFixture.Content();
            Simulation sim = DollarFixture.Run(content, 1);
            foreach (var pair in content.Dollars.StartGdp)
            {
                Assert.That(sim.Dollars.Yearly(pair.Key), Is.EqualTo(pair.Value).Within(pair.Value * 1e-3), pair.Key);
            }
        }

        [Test]
        public void AnnexationGivesTheWeightedAverageRate()
        {
            ModelSet models = DollarFixture.Models(DollarFixture.Content());
            DollarFixture.CloseBooks(models);
            double own = models.Dollars.Rate("idn");
            double taken = models.Dollars.Rate("jpn");
            models.War.Map.Annex(models.War.Map.OwnedBy("jpn").First(), "idn");
            double mixed = models.Dollars.Rate("idn");

            Assert.That(mixed, Is.GreaterThan(System.Math.Min(own, taken)));
            Assert.That(mixed, Is.LessThan(System.Math.Max(own, taken)));
        }

        [Test]
        public void DebtInDollarsStaysPutWhenProductivityRises()
        {
            ModelSet models = DollarFixture.Models(DollarFixture.Content());
            DollarFixture.CloseBooks(models);
            double rate = models.Dollars.Rate("idn");
            double before = rate * models.Finance.Read("idn").Debt;
            models.Growth.CloseYear(models.Countries, models);
            DollarFixture.CloseBooks(models);

            Assert.That(models.Dollars.Rate("idn"), Is.Not.EqualTo(rate));
            double after = models.Dollars.Rate("idn") * models.Finance.Read("idn").Debt;
            Assert.That(after, Is.EqualTo(before).Within(before * 1e-6));
        }
    }
}
