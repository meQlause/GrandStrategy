using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GS.Shapes;
using NUnit.Framework;

namespace GS.Tests.Shapes
{
    [TestFixture]
    public sealed class ShapeCatalogTests
    {
        private static readonly Dictionary<string, float> None = new Dictionary<string, float>();

        [Test]
        public void BoxIsClosedAndFacesOutward()
        {
            ShapeMesh mesh = ShapeFixture
                .Small("{\"cube\": {\"parts\": [{\"box\": [2, 4, 6]}]}}")
                .Build("cube", None, new ShapeRequest(1, 0));
            Assert.That(mesh.Triangles, Has.Count.EqualTo(36));
            Assert.That(ShapeFixture.Volume(mesh), Is.EqualTo(48f).Within(0.01f));
        }

        [Test]
        public void FormulasFollowInputs()
        {
            ShapeCatalog catalog = ShapeFixture.Small("{\"bar\": {\"parts\": [{\"box\": [\"2+gen*3\", 1, 1]}]}}");
            float early = ShapeFixture.Reach(catalog.Build("bar", None, new ShapeRequest(1, 0)));
            var late = new Dictionary<string, float> { ["gen"] = 2f };
            Assert.That(early, Is.EqualTo(2f).Within(0.001f));
            float grown = ShapeFixture.Reach(catalog.Build("bar", late, new ShapeRequest(1, 0)));
            Assert.That(grown, Is.EqualTo(8f).Within(0.001f));
        }

        [Test]
        public void MirroredPartKeepsItsFacesOutward()
        {
            const string Json = "{\"pair\": {\"parts\": [{\"mirror\": \"y\", \"box\": [1, 1, 1], \"at\": [0, 3, 0]}]}}";
            ShapeMesh mesh = ShapeFixture.Small(Json).Build("pair", None, new ShapeRequest(1, 0));
            Assert.That(ShapeFixture.Volume(mesh), Is.EqualTo(2f).Within(0.01f));
        }

        [Test]
        public void UnknownShapeIsNamedInTheError()
        {
            ShapeCatalog catalog = ShapeFixture.Small("{\"bar\": {\"parts\": [{\"use\": \"missing\"}]}}");
            var request = new ShapeRequest(1, 0);
            var error = Assert.Throws<InvalidDataException>(() => catalog.Build("bar", None, request));
            Assert.That(error!.Message, Does.Contain("missing"));
        }

        [Test]
        public void SameSeedGivesTheSameMeshOnEveryThread()
        {
            ShapeCatalog catalog = ShapeFixture.Catalog();
            var inputs = new Dictionary<string, float> { ["gen"] = 3f, ["cerdas"] = 1f };
            Task<ShapeMesh>[] work = Enumerable
                .Range(0, 4)
                .Select(_ => Task.Run(() => catalog.Build("mbt_gen3", inputs, new ShapeRequest(9, 1, 900))))
                .ToArray();
            Task.WaitAll(work);
            foreach (Task<ShapeMesh> other in work.Skip(1))
            {
                Assert.That(other.Result.Triangles, Is.EqualTo(work[0].Result.Triangles));
                Assert.That(other.Result.Vertices, Is.EqualTo(work[0].Result.Vertices));
            }
        }

        [Test]
        public void EveryMapModelFitsItsBudgetInEveryAge()
        {
            ShapeCatalog catalog = ShapeFixture.Catalog();
            ForgeBook book = ShapeFixture.Forge();
            foreach (string name in book.Models)
            {
                foreach (int age in new[] { 0, 3, 6 })
                {
                    var inputs = new Dictionary<string, float> { ["gen"] = age };
                    ShapeMesh mesh = catalog.Build(name, inputs, new ShapeRequest(1, 0, book.Budget(0)));
                    Assert.That(mesh.Triangles.Count / 3, Is.InRange(12, book.Budget(0)), name + " " + age);
                    Assert.That(mesh.Vertices, Has.Count.LessThan(ushort.MaxValue), name);
                }
            }
        }
    }
}
