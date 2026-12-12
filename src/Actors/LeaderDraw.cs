using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Actors
{
    public static class LeaderDraw
    {
        private const int MaximumTraits = 2;

        public static Leader Next(LeaderRules rules, SeededRandom random, TermStart start)
        {
            LeaderRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            SeededRandom source = random ?? throw new ArgumentNullException(nameof(random));
            TermStart begin = start ?? throw new ArgumentNullException(nameof(start));
            int count = 1 + (int)(source.NextDouble() * MaximumTraits);
            int first = (int)(source.NextDouble() * checkedRules.Traits.Count);
            int second = (int)(source.NextDouble() * (checkedRules.Traits.Count - 1));
            second += second >= first ? 1 : 0;
            var traits = new List<LeaderTrait> { checkedRules.Traits[first] };
            if (count > 1)
            {
                traits.Add(checkedRules.Traits[second]);
            }

            AgendaGoal agenda = checkedRules.Agendas[(int)(source.NextDouble() * checkedRules.Agendas.Count)];
            return new Leader(begin, traits, agenda, begin.Year + checkedRules.Term.Pick(source));
        }
    }
}
