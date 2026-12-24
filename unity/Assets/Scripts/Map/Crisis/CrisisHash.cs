namespace GS.Unity.Map
{
    internal static class CrisisHash
    {
        private const int Prime = 16777619;
        private const int Range = 100000;

        public static int From(string key)
        {
            int hash = 17;
            foreach (char letter in key)
            {
                hash = unchecked((hash ^ letter) * Prime);
            }

            return (hash & int.MaxValue) % Range;
        }
    }
}
