namespace GS.Land
{
    public sealed class CellNoise
    {
        private const ulong Stride = 0x9E3779B97F4A7C15UL;
        private const ulong MixFirst = 0xBF58476D1CE4E5B9UL;
        private const ulong MixSecond = 0x94D049BB133111EBUL;
        private const int MantissaShift = 11;
        private const double MantissaScale = 1.0 / (1UL << 53);

        private readonly ulong _seed;

        public CellNoise(long seed)
        {
            _seed = unchecked((ulong)seed * MixFirst);
        }

        public double Unit(int cell)
        {
            ulong mixed = unchecked(_seed + (((ulong)cell + 1UL) * Stride));
            mixed = unchecked((mixed ^ (mixed >> 30)) * MixFirst);
            mixed = unchecked((mixed ^ (mixed >> 27)) * MixSecond);
            return ((mixed ^ (mixed >> 31)) >> MantissaShift) * MantissaScale;
        }
    }
}
