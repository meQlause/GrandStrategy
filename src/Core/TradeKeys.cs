using System;
using System.Linq;

namespace GS.Core
{
    public static class TradeKeys
    {
        public const string ResponseSource = "pasar";
        public const string Tariff = "tariff:";
        public const string Reserve = "reserve:";
        public const string Ban = "ban:";
        public const string Sanction = "sanction:";

        private static readonly string[] Prefixes = { Tariff, Reserve, Ban, Sanction };

        public static bool IsTrade(string key)
        {
            return Prefixes.Any(prefix => key.StartsWith(prefix, StringComparison.Ordinal));
        }
    }
}
