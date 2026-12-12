using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class DiplomacyBookTests
    {
        private static readonly string[] ExpectedAllies = { "bumira", "cyrenex" };
        private static readonly string[] ExpectedArdenia = { "ardenia" };
        private static readonly string[] ExpectedCyrenex = { "cyrenex" };

        [Test]
        public void AlliancesAndTradePactsAreSymmetricAndSorted()
        {
            DiplomacyBook book = NewBook(2);
            book.AddAlliance("cyrenex", "ardenia");
            book.AddAlliance("ardenia", "bumira");
            book.AddAlliance("ardenia", "ardenia");
            book.AddTradePact("bumira", "ardenia");

            Assert.That(book.HasAlliance("ardenia", "cyrenex"), Is.True);
            Assert.That(book.HasAlliance("ardenia", "ardenia"), Is.False);
            Assert.That(book.AlliesOf("ardenia"), Is.EqualTo(ExpectedAllies));
            Assert.That(book.HasTradePact("ardenia", "bumira"), Is.True);
            Assert.That(book.TradePartnersOf("bumira"), Is.EqualTo(ExpectedArdenia));

            Assert.That(book.RemoveAlliance("ardenia", "bumira"), Is.True);
            Assert.That(book.HasAlliance("bumira", "ardenia"), Is.False);
            Assert.That(book.RemoveTradePact("ardenia", "bumira"), Is.True);
            Assert.That(book.HasTradePact("ardenia", "bumira"), Is.False);
        }

        [Test]
        public void CooldownAppliesSymmetricallyAndExpiresAfterConfiguredYears()
        {
            DiplomacyBook book = NewBook(2);
            book.MarkCooldown("ardenia", "bumira", 2005);

            Assert.That(book.IsOnCooldown("bumira", "ardenia", 2005), Is.True);
            Assert.That(book.IsOnCooldown("ardenia", "bumira", 2006), Is.True);
            Assert.That(book.IsOnCooldown("ardenia", "bumira", 2007), Is.False);
        }

        [Test]
        public void OffersCanBeReplacedRemovedAndExpiredByYear()
        {
            DiplomacyBook book = NewBook(2);
            PactOffer first = new PactOffer("ardenia", "bumira", PactKind.Alliance, 2004).WithId("custom-1");
            var second = new PactOffer("ardenia", "cyrenex", PactKind.TradePact, 2006);
            book.AddOffer(first);
            book.AddOffer(second);

            Assert.That(book.Offers, Has.Count.EqualTo(2));
            book.ExpireOffers(2004);
            Assert.That(book.Offers, Has.Count.EqualTo(1));
            Assert.That(book.Offers[0].OfferId, Is.EqualTo(second.OfferId));
            Assert.That(book.RemoveOffer(second.OfferId), Is.True);
            Assert.That(book.Offers, Is.Empty);
        }

        [Test]
        public void ForkForForecastFiltersInactiveCountriesAndIsolatesMutations()
        {
            DiplomacyBook book = NewBook(2);
            book.AddAlliance("ardenia", "cyrenex");
            book.AddAlliance("ardenia", "bumira");
            book.AddTradePact("ardenia", "cyrenex");
            book.AddTradePact("bumira", "cyrenex");
            book.AddOffer(new PactOffer("ardenia", "cyrenex", PactKind.TradePact, 2010));
            book.AddOffer(new PactOffer("bumira", "ardenia", PactKind.Alliance, 2010));
            book.MarkCooldown("ardenia", "cyrenex", 2005);
            book.MarkCooldown("ardenia", "bumira", 2005);

            var active = new HashSet<string> { "ardenia", "cyrenex" };
            DiplomacyBook fork = book.ForkForForecast(active);

            Assert.That(fork.HasAlliance("ardenia", "cyrenex"), Is.True);
            Assert.That(fork.HasAlliance("ardenia", "bumira"), Is.False);
            Assert.That(fork.HasTradePact("bumira", "cyrenex"), Is.False);
            Assert.That(fork.Offers, Has.Count.EqualTo(1));
            Assert.That(fork.IsOnCooldown("ardenia", "cyrenex", 2006), Is.True);

            fork.RemoveAlliance("ardenia", "cyrenex");
            fork.AddTradePact("ardenia", "bumira");
            Assert.That(book.HasAlliance("ardenia", "cyrenex"), Is.True);
            Assert.That(book.HasTradePact("ardenia", "bumira"), Is.False);
        }

        [Test]
        public void RemoveCountryCleansAllPactsOffersAndCooldownsForExtinctCountry()
        {
            DiplomacyBook book = NewBook(2);
            book.AddAlliance("ardenia", "bumira");
            book.AddAlliance("ardenia", "cyrenex");
            book.AddTradePact("bumira", "cyrenex");
            book.AddOffer(new PactOffer("bumira", "ardenia", PactKind.Alliance, 2010));
            book.AddOffer(new PactOffer("ardenia", "cyrenex", PactKind.TradePact, 2010));
            book.MarkCooldown("bumira", "ardenia", 2005);

            book.RemoveCountry("bumira");

            Assert.That(book.AlliesOf("ardenia"), Is.EqualTo(ExpectedCyrenex));
            Assert.That(book.TradePartnersOf("cyrenex"), Is.Empty);
            Assert.That(book.Offers, Has.Count.EqualTo(1));
            Assert.That(book.Offers[0].TargetId, Is.EqualTo("cyrenex"));
            Assert.That(book.IsOnCooldown("bumira", "ardenia", 2005), Is.False);
        }

        private static DiplomacyBook NewBook(int cooldownYears)
        {
            BilateralRules rules = new BilateralRules(2, 3, cooldownYears, 2)
                .WithThresholds(0.15, 0.0)
                .WithCosts(1.0, 0.8, 0.7, 0.5)
                .WithTradeEffects(0.4, 0.5, 0.004);
            return new DiplomacyBook(rules);
        }
    }
}
