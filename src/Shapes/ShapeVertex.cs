using System;
using System.Numerics;

namespace GS.Shapes
{
    public readonly struct ShapeVertex : IEquatable<ShapeVertex>
    {
        public ShapeVertex(Vector3 position, Vector3 normal, ShapeSkin skin, float shade)
        {
            Position = position;
            Normal = normal;
            Skin = skin;
            Shade = shade;
        }

        public Vector3 Position { get; }
        public Vector3 Normal { get; }
        public ShapeSkin Skin { get; }
        public float Shade { get; }

        public static bool operator ==(ShapeVertex left, ShapeVertex right) => left.Equals(right);

        public static bool operator !=(ShapeVertex left, ShapeVertex right) => !left.Equals(right);

        public ShapeVertex WithShade(float shade) => new ShapeVertex(Position, Normal, Skin, shade);

        public bool Equals(ShapeVertex other) =>
            (Position, Normal, Skin, Shade).Equals((other.Position, other.Normal, other.Skin, other.Shade));

        public override bool Equals(object? obj) => obj is ShapeVertex other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Position, Normal, Skin, Shade);
    }
}
