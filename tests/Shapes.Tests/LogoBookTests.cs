using System.IO;
using System.Linq;
using GS.Shapes;
using NUnit.Framework;

namespace GS.Tests.Shapes
{
    [TestFixture]
    public sealed class LogoBookTests
    {
        private const int Size = 24;

        [Test]
        public void EveryBranchPaintsReadableLogos([Values("darat", "energi", "eksotis", "medis")] string branch)
        {
            ShapeCatalog catalog = ShapeFixture.Catalog();
            LogoBook book = Read(branch);
            Assert.That(book.Names, Is.Not.Empty);
            foreach (string name in book.Names)
            {
                byte[] pixels = book.Find(name)!.Paint(catalog, Size);
                int solid = pixels.Where((_, index) => index % 4 == 3).Count(value => value > 128);
                Assert.That(solid, Is.GreaterThan(Size * Size / 25), name);
            }
        }

        [Test]
        public void BranchAndLaneLogosHaveTheirOwnIds()
        {
            LogoBook book = Read("darat");
            Assert.That(book.Find("darat"), Is.Not.Null);
            Assert.That(book.Find("darat.lapis_baja"), Is.Not.Null);
            Assert.That(book.Find("tidak_ada"), Is.Null);
        }

        private static LogoBook Read(string branch)
        {
            var book = new LogoBook();
            book.Add(branch, File.ReadAllText(Path.Combine(ShapeFixture.Folder("TechLooks"), branch + ".json")));
            return book;
        }
    }
}
