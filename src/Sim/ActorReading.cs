using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    public sealed class ActorReading
    {
        internal ActorReading(Government government, Amounts levers, IReadOnlyList<ActorEvent> events)
        {
            Capital = government.Capital;
            LeaderNumber = government.Leader.Number;
            Traits = government.Leader.Traits.Select(trait => trait.TraitId).ToList();
            AgendaId = government.Leader.Agenda.GoalId;
            Levers = levers;
            Events = events;
        }

        public double Capital { get; }

        public int LeaderNumber { get; }

        public IReadOnlyList<string> Traits { get; }

        public string AgendaId { get; }

        public Amounts Levers { get; }

        public IReadOnlyList<ActorEvent> Events { get; }
    }
}
