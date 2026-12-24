using System;
using System.Threading;

namespace GS.Core
{
    internal sealed class SeriesBlock
    {
        private const int SpareSlots = 4;
        private const int GrowthDivisor = 8;

        private int _used;

        public SeriesBlock(int filled)
        {
            int capacity = filled + (filled / GrowthDivisor) + SpareSlots;
            Times = new int[capacity];
            Values = new double[capacity];
            _used = filled;
        }

        public int[] Times { get; }

        public double[] Values { get; }

        public bool TryClaim(int slot) =>
            slot < Times.Length && Interlocked.CompareExchange(ref _used, slot + 1, slot) == slot;

        public SeriesBlock CopyWithRoom(int first, int count)
        {
            var copy = new SeriesBlock(count);
            Array.Copy(Times, first, copy.Times, 0, count);
            Array.Copy(Values, first, copy.Values, 0, count);
            return copy;
        }
    }
}
