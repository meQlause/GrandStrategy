using System.Collections.Generic;

namespace GS.Core
{
    public sealed class RelationStarts
    {
        private readonly IReadOnlyDictionary<string, RelationStart> _pairs;
        private readonly RelationStart _fallback;

        public RelationStarts(IReadOnlyDictionary<string, RelationStart> pairs, RelationStart fallback)
        {
            _pairs = pairs;
            _fallback = fallback;
        }

        public static RelationStarts Neutral { get; } =
            new RelationStarts(new Dictionary<string, RelationStart>(), new RelationStart(0.0, 0.0));

        public RelationStart For(string pairKey)
        {
            return _pairs.TryGetValue(pairKey, out RelationStart? found) ? found : _fallback;
        }
    }
}
