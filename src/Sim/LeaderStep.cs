using System.Collections.Generic;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal sealed class LeaderStep : Forkable
    {
        private readonly LeaderRules _rules;
        private SeededRandom _random;

        public LeaderStep(LeaderRules rules, SeededRandom random)
        {
            _rules = rules;
            _random = random;
        }

        public Leader Install(Country country, TermStart start)
        {
            Leader leader = LeaderDraw.Next(_rules, _random, start);
            foreach (LeaderTrait trait in leader.Traits)
            {
                foreach (Modifier modifier in trait.Modifiers)
                {
                    country.Modifiers.Put(modifier);
                }
            }

            return leader;
        }

        public List<ActorEvent> Rotate(Country country, Government government, TermStart start)
        {
            Leader old = government.Leader;
            bool isMet = old.IsAgendaMet(start.Metrics);
            government.Grant(isMet ? _rules.AgendaBonus : 0.0, CapitalReasons.Agenda);
            foreach (LeaderTrait trait in old.Traits)
            {
                country.Modifiers.RemoveSource(trait.Source);
            }

            government.Replace(Install(country, start));
            var stamp = new EventStamp(start.Year, country.CountryId);
            return new List<ActorEvent>
            {
                ActorEvent.AgendaResult(stamp, old, isMet, _rules.AgendaBonus),
                ActorEvent.LeaderStarted(stamp, government.Leader),
            };
        }

        protected override void Rewire(ForkMap map)
        {
            _random = map.Fork(_random);
        }
    }
}
