using System.Collections.Generic;
using System.Numerics;
using GS.Shapes;
using NUnit.Framework;

namespace GS.Tests.Shapes
{
    [TestFixture]
    public sealed class ShapePeaksTests
    {
        [Test]
        public void ChimneyMouthsAreFoundAtTheirCenters()
        {
            const string Json =
                "{\"plant\": {\"parts\": [{\"box\": [40, 40, 4]}, {\"count\": 2, \"at\": [\"-10+20*i\", 0, 0], "
                + "\"lathe\": [[1, 0], [1, 20]], \"sides\": 12}]}}";
            ShapeMesh mesh = ShapeFixture
                .Small(Json)
                .Build("plant", new Dictionary<string, float>(), new ShapeRequest(1, 0));
            IReadOnlyList<Vector3> peaks = ShapePeaks.Find(mesh);
            Assert.That(peaks, Has.Count.EqualTo(2));
            foreach (Vector3 peak in peaks)
            {
                Assert.That(System.Math.Abs(peak.X), Is.EqualTo(10f).Within(0.6f));
                Assert.That(peak.Y, Is.Zero.Within(0.6f));
            }
        }
    }
}
