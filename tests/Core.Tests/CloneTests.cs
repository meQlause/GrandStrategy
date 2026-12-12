using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class CloneTests
    {
        [Test]
        public void ACountryCloneIsIndependentOfTheOriginal()
        {
            Country country = NewCountry();
            country.Modifiers.Put(new Modifier("weather", "farm", 2.0, 0.0));
            country.Coverage.Record(new Dictionary<string, double> { { "food", 1.0 } });
            Country copy = country.Clone();
            copy.Ledger.Add("food", 5.0);
            copy.Modifiers.Put(new Modifier("extra", "farm", 3.0, 0.0));
            copy.Coverage.Record(new Dictionary<string, double> { { "food", 0.0 } });
            Assert.That(country.Ledger.Get("food"), Is.EqualTo(10.0));
            Assert.That(country.Modifiers.Resolve("farm", 1.0), Is.EqualTo(2.0));
            Assert.That(country.Coverage.Average("food"), Is.EqualTo(1.0));
            Assert.That(copy.Ledger.Get("food"), Is.EqualTo(15.0));
            Assert.That(copy.Modifiers.Resolve("farm", 1.0), Is.EqualTo(6.0));
            Assert.That(copy.Coverage.Average("food"), Is.EqualTo(0.5));
        }

        [Test]
        public void ACloneKeepsTheLastRunsAndPoolUse()
        {
            Country country = NewCountry();
            country.Record(new RecipeRun("farm", 4.0, null));
            Assert.That(country.Clone().LastRuns["farm"].Rate, Is.EqualTo(4.0));
        }

        [Test]
        public void RemovingASourceDropsOnlyItsModifiers()
        {
            var set = new ModifierSet();
            set.Put(new Modifier("leader-a", "farm", 2.0, 0.0));
            set.Put(new Modifier("leader-a", "mine", 2.0, 0.0));
            set.Put(new Modifier("leader-ab", "farm", 3.0, 0.0));
            set.RemoveSource("leader-a");
            Assert.That(set.Resolve("farm", 1.0), Is.EqualTo(3.0));
            Assert.That(set.Resolve("mine", 1.0), Is.EqualTo(1.0));
        }

        private static Country NewCountry()
        {
            var ledger = new StockLedger();
            ledger.Add("food", 10.0);
            return new Country("one", ledger, new Dictionary<string, double>(), new List<Province>());
        }
    }
}
