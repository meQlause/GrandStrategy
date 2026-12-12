using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class RelationTally
    {
        private readonly Dictionary<string, Dictionary<string, RelationCause>> _causes =
            new Dictionary<string, Dictionary<string, RelationCause>>();

        public RelationTally Copy()
        {
            var copy = new RelationTally();
            foreach (KeyValuePair<string, Dictionary<string, RelationCause>> pair in _causes)
            {
                copy._causes[pair.Key] = new Dictionary<string, RelationCause>(pair.Value);
            }

            return copy;
        }

        public void Add(string holder, string target, RelationCause cause)
        {
            RelationCause added = cause ?? throw new ArgumentNullException(nameof(cause));
            if (Math.Abs(added.Amount) <= 1e-15)
            {
                return;
            }

            string pair = RelationRules.PairKey(holder, target);
            if (!_causes.TryGetValue(pair, out Dictionary<string, RelationCause>? entry))
            {
                entry = new Dictionary<string, RelationCause>();
                _causes[pair] = entry;
            }

            string key = added.Kind + "|" + added.ActorId;
            double before = entry.TryGetValue(key, out RelationCause? known) ? known.Amount : 0.0;
            entry[key] = new RelationCause(added.Kind, added.ActorId, before + added.Amount);
        }

        public RelationCause? Top(string holder, string target, double direction)
        {
            string pair = RelationRules.PairKey(holder, target);
            if (!_causes.TryGetValue(pair, out Dictionary<string, RelationCause>? entry))
            {
                return null;
            }

            return entry
                .Values.Where(cause => cause.Amount * direction > 0.0)
                .OrderByDescending(cause => cause.Amount * direction)
                .ThenBy(cause => cause.Kind, StringComparer.Ordinal)
                .ThenBy(cause => cause.ActorId, StringComparer.Ordinal)
                .FirstOrDefault();
        }
    }
}
