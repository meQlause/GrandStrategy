using System;
using System.Globalization;

namespace GS.Shapes
{
    public readonly struct ShapeColor : IEquatable<ShapeColor>
    {
        public ShapeColor(float red, float green, float blue)
        {
            Red = Math.Clamp(red, 0f, 1f);
            Green = Math.Clamp(green, 0f, 1f);
            Blue = Math.Clamp(blue, 0f, 1f);
        }

        public float Red { get; }
        public float Green { get; }
        public float Blue { get; }

        public static bool operator ==(ShapeColor left, ShapeColor right) => left.Equals(right);

        public static bool operator !=(ShapeColor left, ShapeColor right) => !left.Equals(right);

        public static ShapeColor Parse(string hex)
        {
            string text = hex ?? throw new ArgumentNullException(nameof(hex));
            int value = int.Parse(text.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return new ShapeColor(((value >> 16) & 255) / 255f, ((value >> 8) & 255) / 255f, (value & 255) / 255f);
        }

        public static ShapeColor Mix(ShapeColor first, ShapeColor second, float part)
        {
            float red = first.Red + ((second.Red - first.Red) * part);
            float green = first.Green + ((second.Green - first.Green) * part);
            return new ShapeColor(red, green, first.Blue + ((second.Blue - first.Blue) * part));
        }

        public ShapeColor Shifted(float warmth, float tone)
        {
            return new ShapeColor(Red * (1f + tone + warmth), Green * (1f + tone), Blue * (1f + tone - warmth));
        }

        public bool Equals(ShapeColor other) => (Red, Green, Blue).Equals((other.Red, other.Green, other.Blue));

        public override bool Equals(object? obj) => obj is ShapeColor other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Red, Green, Blue);
    }
}
