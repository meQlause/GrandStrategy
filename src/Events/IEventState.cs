using System.Collections.Generic;

namespace GS.Events
{
    public interface IEventState
    {
        IReadOnlyList<string> ScopeIds(EventScope scope);

        double Read(string scopeId, string metric);
    }
}
