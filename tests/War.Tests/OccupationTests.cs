using System.Collections.Generic;
using GS.Core;
using GS.War;
using NUnit.Framework;

namespace GS.Tests.War
{
    [TestFixture]
    public sealed class OccupationTests
    {
        [Test]
        public void OccupationCutsTheOwnersOutputAndFeedsTheOccupierAtReducedEfficiency()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            OccupationModifiers.Apply(map, WarFixture.Index(countries), Terms(), null);
            Assert.That(countries[0].Modifiers.Resolve("mine", 100.0), Is.EqualTo(130.0).Within(1e-9));
            Assert.That(countries[1].Modifiers.Resolve("mine", 100.0), Is.EqualTo(40.0).Within(1e-9));
        }

        [Test]
        public void RestoringControlRemovesTheModifiers()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            OccupationModifiers.Apply(map, WarFixture.Index(countries), Terms(), null);
            map.Restore("beta1");
            OccupationModifiers.Apply(map, WarFixture.Index(countries), Terms(), null);
            Assert.That(countries[0].Modifiers.Resolve("mine", 100.0), Is.EqualTo(100.0));
            Assert.That(countries[1].Modifiers.Resolve("mine", 100.0), Is.EqualTo(100.0));
        }

        [Test]
        public void OccupationBurdenIncludesTerritoryHeldOutsideTheHomeCountry()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            Assert.That(OccupationModifiers.HeldShare(map, "alpha"), Is.EqualTo(0.6).Within(1e-9));
            Assert.That(OccupationModifiers.HeldShare(map, "beta"), Is.EqualTo(0.0));
        }

        [Test]
        public void TheLevyMovesStockFromOwnerToOccupierAtEfficiency()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            OccupationLevy.Collect(map, WarFixture.Index(countries), Terms(), null);
            Assert.That(countries[1].Ledger.Get(WarFixture.Mineral), Is.EqualTo(470.0).Within(1e-9));
            Assert.That(countries[0].Ledger.Get(WarFixture.Mineral), Is.EqualTo(515.0).Within(1e-9));
        }

        [Test]
        public void TheLevySkipsOccupationsWhoseSidesAreNotPartOfTheForecast()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            var partial = new Dictionary<string, Country> { { "alpha", countries[0] } };
            Assert.DoesNotThrow(() => OccupationLevy.Collect(map, partial, Terms(), null));
            Assert.That(countries[0].Ledger.Get(WarFixture.Mineral), Is.EqualTo(500.0).Within(1e-9));
        }

        [Test]
        public void AnnexingMovesOwnershipAndTheProvincesShareOfStocks()
        {
            IReadOnlyList<Country> countries = WarFixture.Countries();
            var map = new TerritoryMap(countries);
            map.Occupy("beta1", "alpha");
            Annexation.Transfer(map, WarFixture.Index(countries), "beta1", Terms());
            Assert.That(map.Owner("beta1"), Is.EqualTo("alpha"));
            Assert.That(countries[0].Ledger.Get(WarFixture.People), Is.EqualTo(1400.0).Within(1e-9));
            Assert.That(countries[1].Ledger.Get(WarFixture.People), Is.EqualTo(600.0).Within(1e-9));
        }

        private static OccupationRules Terms()
        {
            return WarFixture.Rules().Terms.Occupation;
        }
    }
}
