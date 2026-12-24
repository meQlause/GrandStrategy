using System;
using System.Collections.Generic;
using System.Linq;
using EffectList = System.Collections.Generic.List<GS.Core.ProgramEffect>;
using Effects = System.Collections.Generic.IReadOnlyList<GS.Core.ProgramEffect>;

namespace GS.Core
{
    public sealed class ProgramPackage
    {
        private readonly Effects[][] _shifts;

        public ProgramPackage(string target, IReadOnlyList<Effects> levels)
        {
            Target = target;
            Levels = levels ?? throw new ArgumentNullException(nameof(levels));
            Source = "tuas:" + target;
            _shifts = new Effects[levels.Count][];
            for (int step = 0; step < levels.Count; step++)
            {
                _shifts[step] = new Effects[levels.Count];
                for (int start = 0; start < levels.Count; start++)
                {
                    _shifts[step][start] = Shift(levels, step, start);
                }
            }
        }

        public string Target { get; }

        public string Source { get; }

        public IReadOnlyList<Effects> Levels { get; }

        public Effects Between(int start, int step) => _shifts[Bound(step)][Bound(start)];

        private static EffectList Shift(IReadOnlyList<Effects> levels, int step, int start)
        {
            var names = levels.SelectMany(level => level).Select(effect => effect.Target).Distinct();
            return names
                .Select(name => Change(name, levels[start], levels[step]).WithSpan(Span(levels, name)))
                .ToList();
        }

        private static double Span(IReadOnlyList<Effects> levels, string target)
        {
            var all = levels.SelectMany(level => level).Where(effect => effect.Target == target);
            return all.Max(effect => Math.Max(Math.Abs(effect.Multiplier - 1.0), Math.Abs(effect.Addend)));
        }

        private static ProgramEffect Change(string target, Effects before, Effects after)
        {
            ProgramEffect? old = before.FirstOrDefault(effect => effect.Target == target);
            ProgramEffect? now = after.FirstOrDefault(effect => effect.Target == target);
            double multiplier = (now?.Multiplier ?? 1.0) / (old?.Multiplier ?? 1.0);
            double addend = (now?.Addend ?? 0.0) - (old?.Addend ?? 0.0);
            return new ProgramEffect(target, multiplier, addend, Math.Max(now?.Years ?? 0.0, old?.Years ?? 0.0));
        }

        private int Bound(int step) => Math.Max(0, Math.Min(Levels.Count - 1, step));
    }
}
