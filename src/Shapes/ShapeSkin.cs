using System;

namespace GS.Shapes
{
    public readonly struct ShapeSkin : IEquatable<ShapeSkin>
    {
        public const int Glow = 6;

        public ShapeSkin(int slot, float team, float edge)
        {
            Slot = slot;
            Team = team;
            Edge = edge;
        }

        public int Slot { get; }
        public float Team { get; }
        public float Edge { get; }

        public static bool operator ==(ShapeSkin left, ShapeSkin right) => left.Equals(right);

        public static bool operator !=(ShapeSkin left, ShapeSkin right) => !left.Equals(right);

        public ShapeSkin AsEdge() => new ShapeSkin(Slot, Team, 1f);

        public bool Equals(ShapeSkin other) => (Slot, Team, Edge).Equals((other.Slot, other.Team, other.Edge));

        public override bool Equals(object? obj) => obj is ShapeSkin other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Slot, Team, Edge);
    }
}
