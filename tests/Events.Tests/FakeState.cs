using System.Collections.Generic;
using GS.Events;

namespace GS.Tests.Events
{
    internal sealed class FakeState : IEventState
    {
        private readonly Dictionary<EventScope, List<string>> _scopes = new Dictionary<EventScope, List<string>>();
        private readonly Dictionary<(string, string), double> _values = new Dictionary<(string, string), double>();

        public FakeState Scope(EventScope scope, params string[] ids)
        {
            _scopes[scope] = new List<string>(ids);
            return this;
        }

        public FakeState Set(string scopeId, string metric, double value)
        {
            _values[(scopeId, metric)] = value;
            return this;
        }

        public IReadOnlyList<string> ScopeIds(EventScope scope)
        {
            return _scopes.TryGetValue(scope, out List<string>? ids) ? ids : new List<string>();
        }

        public double Read(string scopeId, string metric)
        {
            return _values.TryGetValue((scopeId, metric), out double value) ? value : 0.0;
        }
    }
}
