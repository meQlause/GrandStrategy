using System;

namespace GS.Core
{
    public sealed class SeededRandom : Forkable
    {
        private const ulong Increment = 0x9E3779B97F4A7C15UL;
        private const ulong MixFirst = 0xBF58476D1CE4E5B9UL;
        private const ulong MixSecond = 0x94D049BB133111EBUL;
        private const int MantissaShift = 11;
        private const double MantissaScale = 1.0 / (1UL << 53);

        private ulong _state;

        public SeededRandom(long seed)
        {
            _state = unchecked((ulong)seed);
        }

        public static SeededRandom Split(long seed, params long[] keys)
        {
            var stream = new SeededRandom(seed);
            foreach (long key in keys ?? throw new ArgumentNullException(nameof(keys)))
            {
                stream = new SeededRandom(unchecked((long)stream.NextBits()) ^ key);
            }

            return stream;
        }

        public ulong NextBits()
        {
            _state = unchecked(_state + Increment);
            ulong mixed = _state;
            mixed = unchecked((mixed ^ (mixed >> 30)) * MixFirst);
            mixed = unchecked((mixed ^ (mixed >> 27)) * MixSecond);
            return mixed ^ (mixed >> 31);
        }

        public double NextDouble()
        {
            return (NextBits() >> MantissaShift) * MantissaScale;
        }

        public double NextRange(double minimum, double maximum)
        {
            if (maximum < minimum)
            {
                throw new ArgumentException("maximum must not be below minimum");
            }

            return minimum + ((maximum - minimum) * NextDouble());
        }
    }
}
