using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class ModifierSetTests
    {
        [Test]
        public void NoModifiersLeavesBaseRate()
        {
            Assert.That(new ModifierSet().Resolve("farm", 10), Is.EqualTo(10));
        }

        [Test]
        public void AdditiveAndMultiplicativeCombine()
        {
            var set = new ModifierSet();
            set.Put(new Modifier("law", "farm", 1.0, 5));
            set.Put(new Modifier("tech", "farm", 2.0, 0));
            set.Put(new Modifier("terrain", "farm", 1.5, 0));
            Assert.That(set.Resolve("farm", 10), Is.EqualTo(45));
        }

        [Test]
        public void OtherRecipesAreUntouched()
        {
            var set = new ModifierSet();
            set.Put(new Modifier("tech", "mine", 3.0, 0));
            Assert.That(set.Resolve("farm", 10), Is.EqualTo(10));
        }

        [Test]
        public void PutReplacesSameSourceAndTarget()
        {
            var set = new ModifierSet();
            set.Put(new Modifier("weather", "farm", 0.5, 0));
            set.Put(new Modifier("weather", "farm", 2.0, 0));
            Assert.That(set.Resolve("farm", 10), Is.EqualTo(20));
        }

        [Test]
        public void PutByValuesReplacesAndRefreshesTheAnswer()
        {
            var set = new ModifierSet();
            set.Put("weather", "farm", 0.5, 0.0);
            Assert.That(set.Resolve("farm", 10), Is.EqualTo(5));
            set.Put("weather", "farm", 2.0, 1.0);
            var same = new ModifierSet();
            same.Put(new Modifier("weather", "farm", 2.0, 1.0));
            Assert.That(set.Resolve("farm", 10), Is.EqualTo(same.Resolve("farm", 10)));
        }

        [Test]
        public void ResultNeverNegative()
        {
            var set = new ModifierSet();
            set.Put(new Modifier("curse", "farm", 1.0, -100));
            Assert.That(set.Resolve("farm", 10), Is.EqualTo(0));
        }
    }
}
