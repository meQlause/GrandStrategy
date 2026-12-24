using System;
using System.Collections.Generic;

namespace GS.Shapes
{
    public sealed class LogoLook
    {
        private const int Detail = 1;

        internal LogoLook(string shape, IReadOnlyDictionary<string, float> inputs, int seed)
        {
            Shape = shape;
            Inputs = inputs;
            Seed = seed;
        }

        public string Shape { get; }
        public IReadOnlyDictionary<string, float> Inputs { get; }
        public int Seed { get; }
        internal float Yaw { get; set; }
        internal float Pitch { get; set; }
        internal float Squash { get; set; }

        public byte[] Paint(ShapeCatalog catalog, int size)
        {
            ShapeCatalog known = catalog ?? throw new ArgumentNullException(nameof(catalog));
            ShapeMesh mesh = known.Build(Shape, Inputs, new ShapeRequest(Seed, Detail));
            return LogoPainter.Paint(mesh, new LogoView(size, Yaw, Pitch, Squash));
        }
    }
}
