using System.Collections.Generic;

namespace GS.Events
{
    internal sealed class CooldownBook
    {
        private readonly Dictionary<(string Family, string ScopeId), long> _last =
            new Dictionary<(string Family, string ScopeId), long>();

        public bool IsCooling(string family, string scopeId, long tick, long cooldown)
        {
            return _last.TryGetValue((family, scopeId), out long last) && tick - last < cooldown;
        }

        public void Mark(string family, string scopeId, long tick)
        {
            _last[(family, scopeId)] = tick;
        }
    }
}
