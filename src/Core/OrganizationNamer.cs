using System;
using System.Collections.Generic;
using WordList = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Core
{
    public sealed class OrganizationNamer
    {
        private const long HashMultiplier = 31;
        private readonly ProceduralNamingRules _rules;
        private readonly long _seed;

        public OrganizationNamer(ProceduralNamingRules rules, long seed)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _seed = seed;
        }

        public string NextName(string typeId, int sequence, ISet<string> usedNames)
        {
            string kind = typeId ?? throw new ArgumentNullException(nameof(typeId));
            ISet<string> used = usedNames ?? throw new ArgumentNullException(nameof(usedNames));
            if (!_rules.IsActive)
            {
                return FallbackName(kind, sequence, used);
            }

            WordList prefixes = _rules.PrefixesFor(kind);
            if (prefixes.Count == 0)
            {
                prefixes = new[] { kind };
            }

            return PickUnique(prefixes, kind, sequence, used);
        }

        private static string FallbackName(string stem, int sequence, ISet<string> used)
        {
            int counter = Math.Max(1, sequence);
            string candidate = stem + " " + counter;
            while (used.Contains(candidate))
            {
                counter++;
                candidate = stem + " " + counter;
            }

            return candidate;
        }

        private static long HashText(string text)
        {
            long hash = 0;
            for (int index = 0; index < text.Length; index++)
            {
                hash = unchecked((hash * HashMultiplier) + text[index]);
            }

            return hash;
        }

        private string PickUnique(WordList prefixes, string typeId, int sequence, ISet<string> used)
        {
            SeededRandom random = SeededRandom.Split(_seed, HashText(typeId), sequence);
            var cursor = new NameCursor(prefixes, _rules.Descriptors, _rules.Suffixes, random);
            int slots = prefixes.Count * _rules.Descriptors.Count * (_rules.Suffixes.Count + 1);
            for (int offset = 0; offset < slots; offset++)
            {
                string candidate = cursor.Format(offset);
                if (!used.Contains(candidate))
                {
                    return candidate;
                }
            }

            return FallbackName(cursor.Format(0), sequence, used);
        }

        private readonly struct NameCursor
        {
            private readonly WordList _prefixes;
            private readonly WordList _descriptors;
            private readonly WordList _suffixes;
            private readonly int _prefixStart;
            private readonly int _descriptorStart;
            private readonly int _suffixStart;

            public NameCursor(WordList prefixes, WordList descriptors, WordList suffixes, SeededRandom random)
            {
                _prefixes = prefixes;
                _descriptors = descriptors;
                _suffixes = suffixes;
                _prefixStart = PickIndex(random, prefixes.Count);
                _descriptorStart = PickIndex(random, descriptors.Count);
                _suffixStart = PickIndex(random, suffixes.Count + 1);
            }

            public string Format(int offset)
            {
                int prefixIdx = (_prefixStart + offset) % _prefixes.Count;
                int descIdx = (_descriptorStart + (offset / _prefixes.Count)) % _descriptors.Count;
                int suffixMod = _suffixes.Count + 1;
                int suffixIdx = (_suffixStart + (offset / (_prefixes.Count * _descriptors.Count))) % suffixMod;
                string stem = _prefixes[prefixIdx] + " " + _descriptors[descIdx];
                return suffixIdx < _suffixes.Count ? stem + " " + _suffixes[suffixIdx] : stem;
            }

            private static int PickIndex(SeededRandom random, int count)
            {
                return count <= 1 ? 0 : Math.Min(count - 1, (int)(random.NextDouble() * count));
            }
        }
    }
}
