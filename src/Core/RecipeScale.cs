using System;

namespace GS.Core
{
    public readonly struct RecipeScale : IEquatable<RecipeScale>
    {
        public RecipeScale(double capacity, string? stockId, double factor)
        {
            Capacity = capacity;
            StockId = stockId;
            Factor = factor;
        }

        public double Capacity { get; }

        public string? StockId { get; }

        public double Factor { get; }

        public static bool operator ==(RecipeScale left, RecipeScale right) => left.Equals(right);

        public static bool operator !=(RecipeScale left, RecipeScale right) => !left.Equals(right);

        public bool Equals(RecipeScale other) =>
            Math.Abs(Capacity - other.Capacity) <= 1e-12
            && StockId == other.StockId
            && Math.Abs(Factor - other.Factor) <= 1e-12;

        public override bool Equals(object? obj) => obj is RecipeScale other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Capacity, StockId, Factor);
    }
}
