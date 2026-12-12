using System;
using System.Collections.Generic;
using System.Linq;
using Cooldowns = System.Collections.Generic.Dictionary<System.ValueTuple<string, string>, int>;
using Pair = System.ValueTuple<string, string>;

namespace GS.Core
{
    internal static class DiplomacyBookOps
    {
        public static Pair Key(string first, string second) =>
            string.CompareOrdinal(first, second) <= 0 ? (first, second) : (second, first);

        public static bool Involves(Pair pair, string countryId) => pair.Item1 == countryId || pair.Item2 == countryId;

        public static bool IsActivePair(Pair pair, ISet<string> activeIds) =>
            activeIds.Contains(pair.Item1) && activeIds.Contains(pair.Item2);

        public static bool IsActiveOffer(PactOffer offer, ISet<string> activeIds) =>
            activeIds.Contains(offer.ProposerId) && activeIds.Contains(offer.TargetId);

        public static bool SameOffer(PactOffer left, PactOffer right) =>
            left.OfferId == right.OfferId
            || (left.ProposerId == right.ProposerId && left.TargetId == right.TargetId && left.Kind == right.Kind);

        public static bool IsCooling(Cooldowns map, Pair pair, int year, int span) =>
            map.TryGetValue(pair, out int marked) && year < marked + span;

        public static void RemoveCountryCooldowns(Cooldowns map, string countryId)
        {
            foreach (Pair pair in map.Keys.Where(pair => Involves(pair, countryId)).ToList())
            {
                map.Remove(pair);
            }
        }

        public static void CopyPairs(HashSet<Pair> source, HashSet<Pair> target, ISet<string>? active)
        {
            target.UnionWith(active == null ? source : source.Where(item => IsActivePair(item, active)));
        }

        public static void CopyCooldowns(Cooldowns source, Cooldowns target, ISet<string>? active)
        {
            IEnumerable<KeyValuePair<Pair, int>> entries =
                active == null ? source : source.Where(item => IsActivePair(item.Key, active));
            foreach (KeyValuePair<Pair, int> entry in entries)
            {
                target[entry.Key] = entry.Value;
            }
        }

        public static List<string> PartnersOf(HashSet<Pair> pairs, string countryId)
        {
            var partners = new List<string>();
            foreach (Pair pair in pairs)
            {
                if (pair.Item1 == countryId)
                {
                    partners.Add(pair.Item2);
                }
                else if (pair.Item2 == countryId)
                {
                    partners.Add(pair.Item1);
                }
            }

            partners.Sort(StringComparer.Ordinal);
            return partners;
        }
    }
}
