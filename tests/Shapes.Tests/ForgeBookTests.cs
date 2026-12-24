using System.Collections.Generic;
using GS.Shapes;
using NUnit.Framework;

namespace GS.Tests.Shapes
{
    [TestFixture]
    public sealed class ForgeBookTests
    {
        [Test]
        public void AgeFollowsMasteredTechnology()
        {
            ForgeBook book = ShapeFixture.Forge();
            ForgeKind tank = book.Kind("mbt_gen3")!;
            float plain = book.AgeOf(tank, _ => false, _ => 0);
            float some = book.AgeOf(tank, tech => tech == "tank_swarm", _ => 0);
            float most = book.AgeOf(tank, _ => true, _ => 0);
            Assert.That(plain, Is.Zero);
            Assert.That(some, Is.GreaterThan(plain).And.LessThan(most));
            Assert.That(most, Is.EqualTo(ForgeBook.LastAge));
        }

        [Test]
        public void AgeFallsBackToOldTiersWhenNoTechnologyIsKnown()
        {
            ForgeBook book = ShapeFixture.Forge();
            ForgeKind jet = book.Kind("fighter")!;
            Assert.That(book.AgeOf(jet, _ => false, _ => 4), Is.GreaterThan(3f));
        }

        [Test]
        public void ArmyStocksShapeTheDesign()
        {
            ForgeBook book = ShapeFixture.Forge();
            NationDesign heavy = book.Nation("aaa", Stock(300, 100));
            NationDesign light = book.Nation("bbb", Stock(100, 100));
            Assert.That(heavy.Traits["berat"], Is.EqualTo(1f));
            Assert.That(light.Traits["berat"], Is.Zero);
        }

        [Test]
        public void SmallStockChangesDoNotRedesignTheFleet()
        {
            ForgeBook book = ShapeFixture.Forge();
            NationDesign nation = book.Nation("aaa", Stock(200, 100));
            int version = nation.Version;
            book.Nation("aaa", Stock(204, 100));
            Assert.That(nation.Version, Is.EqualTo(version));
        }

        [Test]
        public void NationsKeepTheirOwnPaint()
        {
            ForgeBook book = ShapeFixture.Forge();
            ForgeKind tank = book.Kind("mbt_gen3")!;
            ForgePaint forest = book.Paint(book.Nation("idn", null), tank, 0f);
            ForgePaint desert = book.Paint(book.Nation("sau", null), tank, 0f);
            ForgePaint again = book.Paint(book.Nation("idn", null), tank, 0f);
            Assert.That(forest.Palette.Colors[0], Is.Not.EqualTo(desert.Palette.Colors[0]));
            Assert.That(forest.Palette.Colors[0], Is.EqualTo(again.Palette.Colors[0]));
            Assert.That(forest.Second, Is.EqualTo(again.Second));
        }

        [Test]
        public void CivilModelsCarryNoCamouflage()
        {
            ForgeBook book = ShapeFixture.Forge();
            ForgePaint paint = book.Paint(book.Nation("idn", null), book.Kind("veh_bus")!, 2f);
            Assert.That(paint.Pattern, Is.EqualTo(ForgePattern.Plain));
        }

        private static System.Func<string, double> Stock(double gear, double troops)
        {
            var table = new Dictionary<string, double> { ["peralatan"] = gear, ["pasukan"] = troops };
            return key => table.TryGetValue(key, out double value) ? value : 1.0;
        }
    }
}
