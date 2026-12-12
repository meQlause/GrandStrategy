namespace GS.Unity.Map
{
    internal static class PropHash
    {
        public static float Unit(int first, int second, int third)
        {
            unchecked
            {
                uint value = (uint)first * 73856093u ^ (uint)second * 19349663u ^ (uint)third * 83492791u;
                value ^= value >> 13;
                value *= 1274126177u;
                value ^= value >> 16;
                return (value & 0xFFFFFF) / (float)0x1000000;
            }
        }
    }
}
