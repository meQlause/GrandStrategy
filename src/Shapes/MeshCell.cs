using System;
using System.Numerics;

namespace GS.Shapes
{
    internal readonly struct MeshCell : IEquatable<MeshCell>
    {
        private const float WeldScale = 2000f;

        private readonly int _across;
        private readonly int _along;
        private readonly int _above;

        public MeshCell(Vector3 place)
        {
            _across = (int)MathF.Round(place.X * WeldScale);
            _along = (int)MathF.Round(place.Y * WeldScale);
            _above = (int)MathF.Round(place.Z * WeldScale);
        }

        public bool Equals(MeshCell other) =>
            _across == other._across && _along == other._along && _above == other._above;

        public override bool Equals(object? obj) => obj is MeshCell other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(_across, _along, _above);
    }
}
