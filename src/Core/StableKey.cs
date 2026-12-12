using System;

namespace GS.Core
{
    public static class StableKey
    {
        private const ulong Basis = 0xCBF29CE484222325UL;
        private const ulong Prime = 0x100000001B3UL;

        public static long Hash(string text)
        {
            string key = text ?? throw new ArgumentNullException(nameof(text));
            ulong hash = Basis;
            foreach (char letter in key)
            {
                hash = unchecked((hash ^ letter) * Prime);
            }

            return unchecked((long)hash);
        }
    }
}
