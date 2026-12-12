using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Actors
{
    public sealed class Leader
    {
        public Leader(TermStart start, IReadOnlyList<LeaderTrait> traits, AgendaGoal agenda, int termEnd)
        {
            TermStart begin = start ?? throw new ArgumentNullException(nameof(start));
            Number = begin.Number;
            Start = begin.Metrics;
            Traits = traits;
            Agenda = agenda;
            TermEnd = termEnd;
        }

        public int Number { get; }

        public Amounts Start { get; }

        public IReadOnlyList<LeaderTrait> Traits { get; }

        public AgendaGoal Agenda { get; }

        public int TermEnd { get; }

        public double DelayScale => Traits.Aggregate(1.0, (scale, trait) => scale * trait.DelayScale);

        public Amounts Bias
        {
            get
            {
                var combined = new Dictionary<string, double>();
                foreach (KeyValuePair<string, double> item in Traits.SelectMany(trait => trait.Bias))
                {
                    combined[item.Key] = combined.TryGetValue(item.Key, out double known)
                        ? known * item.Value
                        : item.Value;
                }

                return combined;
            }
        }

        public bool IsAgendaMet(Amounts now)
        {
            Amounts levels = now ?? throw new ArgumentNullException(nameof(now));
            return Agenda.IsMet(Start[Agenda.Metric], levels[Agenda.Metric]);
        }
    }
}
