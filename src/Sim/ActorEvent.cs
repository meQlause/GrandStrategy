using System.Collections.Generic;
using System.Linq;
using GS.Actors;

namespace GS.Sim
{
    public sealed class ActorEvent
    {
        private ActorEvent(ActorEventKind kind, EventStamp stamp, string subject)
        {
            Kind = kind;
            Year = stamp.Year;
            CountryId = stamp.CountryId;
            Subject = subject;
        }

        public ActorEventKind Kind { get; }

        public int Year { get; }

        public string CountryId { get; }

        public string Subject { get; }

        public double Direction { get; private set; }

        public IReadOnlyList<LeverMove> Moves { get; private set; } = new List<LeverMove>();

        public double Amount { get; private set; }

        public int DelayMonths { get; private set; }

        public IReadOnlyList<string> Traits { get; private set; } = new List<string>();

        public IReadOnlyList<ScoreTerm> Reasons { get; private set; } = new List<ScoreTerm>();

        internal static ActorEvent LeaderStarted(EventStamp stamp, Leader leader)
        {
            var started = new ActorEvent(ActorEventKind.LeaderStarted, stamp, leader.Agenda.GoalId);
            started.Traits = leader.Traits.Select(trait => trait.TraitId).ToList();
            return started;
        }

        internal static ActorEvent AgendaResult(EventStamp stamp, Leader leader, bool isMet, double bonus)
        {
            ActorEventKind kind = isMet ? ActorEventKind.AgendaMet : ActorEventKind.AgendaMissed;
            return new ActorEvent(kind, stamp, leader.Agenda.GoalId) { Amount = isMet ? bonus : 0.0 };
        }

        internal static ActorEvent Adopted(EventStamp stamp, Verdict verdict)
        {
            Candidate chosen = verdict.Chosen;
            ActorEventKind kind = ResolveKind(chosen.Label.Kind);
            return new ActorEvent(kind, stamp, chosen.Label.Subject)
            {
                Direction = chosen.Label.Direction,
                Moves = chosen.Label.Moves,
                Amount = chosen.Cost,
                DelayMonths = chosen.DelayMonths,
                Reasons = verdict.Reasons,
            };
        }

        private static ActorEventKind ResolveKind(CandidateKind kind)
        {
            if (kind == CandidateKind.Crisis)
            {
                return ActorEventKind.CrisisOptionAdopted;
            }

            return kind == CandidateKind.Integration ? ActorEventKind.IntegrationAdopted : ActorEventKind.PolicyAdopted;
        }
    }
}
