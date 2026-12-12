using System;
using System.Collections.Generic;
using Names = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Core
{
    public sealed class ProceduralNamingRules
    {
        public ProceduralNamingRules(IReadOnlyDictionary<string, Names> byType, Names descriptors, Names suffixes)
        {
            PrefixesByType = byType ?? throw new ArgumentNullException(nameof(byType));
            Descriptors = descriptors ?? throw new ArgumentNullException(nameof(descriptors));
            Suffixes = suffixes ?? throw new ArgumentNullException(nameof(suffixes));
        }

        public static ProceduralNamingRules None { get; } =
            new ProceduralNamingRules(new Dictionary<string, Names>(), Array.Empty<string>(), Array.Empty<string>());

        public IReadOnlyDictionary<string, Names> PrefixesByType { get; }

        public Names Descriptors { get; }

        public Names Suffixes { get; }

        public bool IsActive => PrefixesByType.Count > 0 && Descriptors.Count > 0;

        public Names PrefixesFor(string typeId)
        {
            return PrefixesByType.TryGetValue(typeId, out Names? list) ? list : Array.Empty<string>();
        }
    }
}
