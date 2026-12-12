using GS.Core;

namespace GS.Events
{
    internal sealed class ActiveEffect
    {
        private readonly Modifier _full;
        private readonly DurationClass _duration;
        private readonly long _start;

        public ActiveEffect(string scopeId, Modifier full, DurationClass duration, long start)
        {
            ScopeId = scopeId;
            _full = full;
            _duration = duration;
            _start = start;
        }

        public string ScopeId { get; }

        public bool IsExpired(long tick)
        {
            return _duration.Shape != DurationShape.Permanent && tick >= _start + _duration.Ticks;
        }

        public Modifier ResolveAt(long tick)
        {
            double strength = Strength(tick);
            double multiplier = 1.0 + ((_full.Multiplier - 1.0) * strength);
            return new Modifier(_full.Source, _full.TargetRecipeId, multiplier, _full.Addend * strength);
        }

        private double Strength(long tick)
        {
            if (_duration.Shape != DurationShape.Fading)
            {
                return 1.0;
            }

            return 1.0 - ((double)(tick - _start) / _duration.Ticks);
        }
    }
}
