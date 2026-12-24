using System.Collections.Generic;
using GS.Events;

namespace GS.Sim
{
    internal sealed partial class EventDesk
    {
        public IReadOnlyList<TroubleReading> Troubles() => _troubles.Active;

        private void Note(EventInstance instance, EventRecord record) =>
            _troubles.Open(instance, record, (TroubleBook.Gravity(instance, _state), _reach.Countries(record.ScopeId)));
    }
}
