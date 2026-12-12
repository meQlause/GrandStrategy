using System;
using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;
using WordList = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class OrganizationBookTests
    {
        private static readonly string[] ExpectedTwo = { "ardenia", "cyrenex" };
        private static readonly string[] ExpectedThree = { "ardenia", "bumira", "cyrenex" };
        private static readonly string[] AllyPrefixes = { "Pakta", "Koalisi" };
        private static readonly string[] BlocPrefixes = { "Uni", "Blok" };
        private static readonly string[] NamingDescriptors = { "Utara", "Samudra" };
        private static readonly string[] NamingSuffixes = { "Terpadu" };

        [Test]
        public void CreateJoinLeaveAndAutoDissolveBelowMinMembers()
        {
            OrganizationBook book = NewBook(seed: 42);
            Organization? tradeBloc = book.Create("ardenia", "bumira", "blok_ekonomi", 2005);
            Assert.That(tradeBloc, Is.Not.Null);
            Assert.That(tradeBloc!.FoundedYear, Is.EqualTo(2005));
            Assert.That(book.Join(tradeBloc.OrganizationId, "cyrenex"), Is.True);
            Assert.That(tradeBloc.Members, Is.EqualTo(ExpectedThree));
            Assert.That(book.ForCountry("cyrenex"), Has.Count.EqualTo(1));

            (double link, double tariff) = book.BestTradeDiscounts("ardenia", "cyrenex");
            Assert.That(link, Is.EqualTo(0.3));
            Assert.That(tariff, Is.EqualTo(0.4));
            Assert.That(book.HasSharedDefense("ardenia", "cyrenex"), Is.False);

            Assert.That(book.Leave(tradeBloc.OrganizationId, "cyrenex"), Is.True);
            Assert.That(book.All, Has.Count.EqualTo(1));
            Assert.That(book.Leave(tradeBloc.OrganizationId, "bumira"), Is.True);
            Assert.That(book.All, Is.Empty);
        }

        [Test]
        public void RemoveCountryDissolvesSmallOrgsAndClearsCooldown()
        {
            OrganizationBook book = NewBook(seed: 7);
            Organization alliance = book.Create("ardenia", "bumira", "aliansi_militer", 2004)!;
            Assert.That(book.HasSharedDefense("ardenia", "bumira"), Is.True);
            book.MarkCooldown("bumira", 2004);
            Assert.That(book.IsOnCooldown("bumira", 2005), Is.True);

            book.RemoveCountry("bumira");

            Assert.That(book.Find(alliance.OrganizationId), Is.Null);
            Assert.That(book.All, Is.Empty);
            Assert.That(book.IsOnCooldown("bumira", 2005), Is.False);
        }

        [Test]
        public void ForkForForecastFiltersInactiveMembersAndIsolatesMutations()
        {
            string[] seedMembers = { "ardenia", "bumira", "cyrenex" };
            var seedOrg = new InitialOrganizationRule("org-0", "Pakta Awal", "aliansi_militer", 2000);
            InitialOrganizationRule initial = seedOrg.WithMembers(seedMembers);
            OrganizationRules rules = NewRules().WithInitial(new[] { initial });
            var baseRules = new DiplomacyRules(BilateralRules.None, BalancingRules.None);
            var diplomacy = new DiplomacyBook(baseRules.WithSystems(rules, EspionageRules.None), 9);
            diplomacy.Organizations.Create("ardenia", "bumira", "blok_ekonomi", 2003);
            diplomacy.Organizations.MarkCooldown("ardenia", 2004);
            diplomacy.Organizations.MarkCooldown("bumira", 2004);

            var active = new HashSet<string> { "ardenia", "cyrenex" };
            DiplomacyBook fork = diplomacy.ForkForForecast(active);

            Assert.That(fork.Organizations.All, Has.Count.EqualTo(1));
            Assert.That(fork.Organizations.All[0].Members, Is.EqualTo(ExpectedTwo));
            Assert.That(fork.Organizations.IsOnCooldown("ardenia", 2005), Is.True);
            Assert.That(fork.Organizations.IsOnCooldown("bumira", 2005), Is.False);

            fork.Organizations.Leave("org-0", "ardenia");
            Assert.That(diplomacy.Organizations.Find("org-0")!.Members, Has.Count.EqualTo(3));
        }

        [Test]
        public void OrganizationNamerIsDeterministicAndAvoidsDuplicates()
        {
            ProceduralNamingRules naming = NewRules().ProceduralNaming;
            var firstNamer = new OrganizationNamer(naming, 12345);
            var secondNamer = new OrganizationNamer(naming, 12345);
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string first = firstNamer.NextName("aliansi_militer", 1, used);
            string repeat = secondNamer.NextName("aliansi_militer", 1, used);
            Assert.That(repeat, Is.EqualTo(first));

            used.Add(first);
            string second = firstNamer.NextName("aliansi_militer", 1, used);
            Assert.That(second, Is.Not.EqualTo(first));
            Assert.That(used.Contains(second), Is.False);
        }

        private static OrganizationBook NewBook(long seed) => new OrganizationBook(NewRules(), seed);

        private static OrganizationRules NewRules()
        {
            var ally = new OrganizationTypeRule("aliansi_militer", 2, 4, 0.1)
                .WithCosts(1.2, 0.6, 0.7)
                .WithEffects(true, 0.0, 0.0, 0.0);
            var bloc = new OrganizationTypeRule("blok_ekonomi", 2, 5, 0.0)
                .WithCosts(1.0, 0.5, 0.5)
                .WithEffects(false, 0.3, 0.4, 0.0);
            var prefixes = new Dictionary<string, WordList>
            {
                { "aliansi_militer", AllyPrefixes },
                { "blok_ekonomi", BlocPrefixes },
            };
            var naming = new ProceduralNamingRules(prefixes, NamingDescriptors, NamingSuffixes);
            return new OrganizationRules(4, 2, 2, new[] { ally, bloc }).WithNaming(naming);
        }
    }
}
