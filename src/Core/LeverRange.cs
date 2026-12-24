using System;
using System.Collections.Generic;
using System.Linq;
using Move = System.Collections.Generic.KeyValuePair<double, int>;

namespace GS.Core
{
    public sealed class LeverRange
    {
        public LeverRange(IReadOnlyList<double> levels, IReadOnlyList<string> names)
        {
            Levels = levels;
            Names = names;
        }

        public IReadOnlyList<double> Levels { get; }

        public IReadOnlyList<string> Names { get; }

        public string? StartName { get; private set; }

        public LeverRange WithStart(string? name) => new LeverRange(Levels, Names) { StartName = name };

        public int StepOf(string name)
        {
            int index = Names.ToList().IndexOf(name);
            return index >= 0 ? index : throw new ArgumentException("unknown level '" + name + "'");
        }

        public int Floor(double value)
        {
            int below = Levels.Count(level => level <= value);
            return Math.Max(0, below - 1);
        }

        public IEnumerable<Move> Moves(int step)
        {
            if (step + 1 < Levels.Count)
            {
                yield return new Move(1.0, step + 1);
            }

            if (step > 0)
            {
                yield return new Move(-1.0, step - 1);
            }
        }
    }
}
