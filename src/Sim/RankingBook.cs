using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyList<GS.Core.Country>;

namespace GS.Sim
{
    internal sealed class RankingBook : Forkable
    {
        private readonly RankingRules? _rules;
        private DominanceTracker? _tracker;

        public RankingBook(RankingRules? rules)
        {
            _rules = rules;
            _tracker = rules == null ? null : new DominanceTracker(rules);
        }

        public IReadOnlyDictionary<string, PowerRanking> Latest { get; private set; } =
            new Dictionary<string, PowerRanking>();

        public static bool IsTopic(string topic) =>
            string.Equals(topic, RankingCause.Topic, StringComparison.OrdinalIgnoreCase);

        public CauseReport Explain(string id) => RankingCause.Build(_rules, Latest, id);

        public IReadOnlyList<DominanceEra> Eras() => _tracker?.Eras() ?? Array.Empty<DominanceEra>();

        public IReadOnlyList<LegacyScore> Legacy() => _tracker?.Legacy() ?? Array.Empty<LegacyScore>();

        public void Update(int year, Countries live, Readers readers)
        {
            if (_rules == null || _tracker == null)
            {
                return;
            }

            var ranked = PowerRanker.Evaluate(_rules, live, readers);
            _tracker.Update(year, ranked, year > TickScheduler.StartYear);
            Latest = ranked.ToDictionary(item => item.CountryId, item => item.Ranking);
            readers.Rankings = Latest;
            readers.DominanceEvents = _tracker.DrainEvents();
        }

        protected override void Rewire(ForkMap map)
        {
            _tracker = map.Fork(_tracker);
        }
    }
}
