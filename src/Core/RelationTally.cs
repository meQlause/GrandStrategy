using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class RelationTally : Forkable
    {
        private Dictionary<string, RelationCause[]> _causes;

        public RelationTally()
        {
            _causes = new Dictionary<string, RelationCause[]>();
        }

        private RelationTally(RelationTally source)
        {
            _causes = new Dictionary<string, RelationCause[]>(source._causes);
        }

        public RelationTally Copy() => new RelationTally(this);

        public void Add(string holder, string target, RelationCause cause)
        {
            RelationCause added = cause ?? throw new ArgumentNullException(nameof(cause));
            if (Math.Abs(added.Amount) <= 1e-15)
            {
                return;
            }

            string pair = RelationRules.PairKey(holder, target);
            RelationCause[] old = _causes.TryGetValue(pair, out RelationCause[]? found)
                ? found
                : Array.Empty<RelationCause>();
            int place = Array.FindIndex(old, item => item.Kind == added.Kind && item.ActorId == added.ActorId);
            double before = place < 0 ? 0.0 : old[place].Amount;
            var next = new RelationCause[place < 0 ? old.Length + 1 : old.Length];
            Array.Copy(old, next, old.Length);
            next[place < 0 ? old.Length : place] = new RelationCause(added.Kind, added.ActorId, before + added.Amount);
            _causes[pair] = next;
        }

        public RelationCause? Top(string holder, string target, double direction)
        {
            string pair = RelationRules.PairKey(holder, target);
            if (!_causes.TryGetValue(pair, out RelationCause[]? entry))
            {
                return null;
            }

            return entry
                .Where(cause => cause.Amount * direction > 0.0)
                .OrderByDescending(cause => cause.Amount * direction)
                .ThenBy(cause => cause.Kind, StringComparer.Ordinal)
                .ThenBy(cause => cause.ActorId, StringComparer.Ordinal)
                .FirstOrDefault();
        }

        protected internal override void Rewire(ForkMap map)
        {
            _causes = map.Copy(_causes);
        }
    }
}
