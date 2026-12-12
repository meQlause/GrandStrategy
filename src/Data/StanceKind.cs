using System.Collections.Generic;

namespace GS.Data
{
    internal sealed class StanceKind
    {
        public StanceKind(string prefix, IReadOnlyList<string> ids)
        {
            Prefix = prefix;
            Ids = ids;
        }

        public string Prefix { get; }

        public IReadOnlyList<string> Ids { get; }
    }
}
