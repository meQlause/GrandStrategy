using System.Collections.Generic;
using System.Linq;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Core
{
    [TestFixture]
    public sealed class SlotTableTests
    {
        private const int Steps = 4000;

        [Test]
        public void ItsOrderMatchesAPlainDictionaryThroughEveryChange()
        {
            var plain = new Dictionary<int, int>();
            var slots = new SlotTable<int, int>();
            var random = new SeededRandom(5);
            for (int step = 0; step < Steps; step++)
            {
                int key = (int)random.NextRange(0.0, 40.0);
                if (random.NextRange(0.0, 3.0) < 1.0)
                {
                    Assert.That(slots.Remove(key), Is.EqualTo(plain.Remove(key)));
                }
                else
                {
                    plain[key] = step;
                    slots[key] = step;
                }

                Assert.That(slots.Keys, Is.EqualTo(plain.Keys));
                Assert.That(slots.Values, Is.EqualTo(plain.Values));
            }
        }

        [Test]
        public void ACopyWithFreedPlacesFillsThemInTheSameOrder()
        {
            SlotTable<string, int> source = Holed();
            SlotTable<string, int> copy = source.Clone();
            foreach (string key in new[] { "x", "y", "z" })
            {
                source[key] = 9;
                copy[key] = 9;
            }

            Assert.That(copy.Keys, Is.EqualTo(source.Keys));
            Assert.That(copy.Keys.First(), Is.Not.EqualTo("a"));
        }

        [Test]
        public void APackedCopyAddsNewKeysAtTheEndLikeACopiedPlainDictionary()
        {
            SlotTable<string, int> packed = Holed().Packed();
            packed["x"] = 9;
            Assert.That(string.Concat(packed.Keys), Is.EqualTo("bdx"));
        }

        [Test]
        public void ChangingACopyLeavesTheSourceAlone()
        {
            SlotTable<string, int> source = Holed();
            SlotTable<string, int> copy = source.Clone();
            copy["b"] = 7;
            copy.Remove("d");
            Assert.That(source["b"], Is.EqualTo(1));
            Assert.That(source.ContainsKey("d"), Is.True);
            Assert.That(source, Has.Count.EqualTo(2));
        }

        private static SlotTable<string, int> Holed()
        {
            var table = new SlotTable<string, int>();
            foreach (string key in new[] { "a", "b", "c", "d" })
            {
                table[key] = table.Count;
            }

            table.Remove("c");
            table.Remove("a");
            return table;
        }
    }
}
