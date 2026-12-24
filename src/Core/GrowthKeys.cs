using System.Collections.Generic;

namespace GS.Core
{
    public static class GrowthKeys
    {
        public const string Source = "kemajuan";
        public const string Schooling = "pendidikan";
        public const string Infrastructure = "infrastruktur";
        public const string Capital = "modal";
        public const string Stability = "stabilitas";
        public const string Integrity = "kebersihan";
        public const string Trade = "dagang";
        public const string Research = "riset";

        public static IReadOnlyList<string> Drivers { get; } =
            new[] { Schooling, Infrastructure, Capital, Stability, Integrity, Trade, Research };
    }
}
