using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Events
{
    internal sealed class EffectLedger : Forkable
    {
        private List<ActiveEffect> _effects = new List<ActiveEffect>();

        public void Add(ActiveEffect effect)
        {
            _effects.Add(effect);
        }

        public void Expire(long tick)
        {
            _effects.RemoveAll(effect => effect.IsExpired(tick));
        }

        public IReadOnlyList<Modifier> For(string scopeId, long tick)
        {
            return _effects
                .Where(effect => effect.ScopeId == scopeId && !effect.IsExpired(tick))
                .Select(effect => effect.ResolveAt(tick))
                .ToList();
        }

        protected override void Rewire(ForkMap map)
        {
            _effects = map.Copy(_effects, list => list.ToList());
        }
    }
}
