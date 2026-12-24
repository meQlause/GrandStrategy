using System;
using System.Collections.Generic;
using System.Linq;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Core
{
    public sealed class PolicyLevels
    {
        public PolicyLevels(Ranges ranges, Steps steps)
        {
            Ranges = ranges;
            Steps = steps;
            Start = steps;
        }

        public Ranges Ranges { get; }

        public Steps Steps { get; }

        public Steps Start { get; private set; }

        public double Value(string target)
        {
            return Ranges.TryGetValue(target, out LeverRange? range) ? range.Levels[Steps[target]] : 0.0;
        }

        public IReadOnlyDictionary<string, double> Values()
        {
            return Steps.Keys.ToDictionary(target => target, Value);
        }

        public PolicyLevels With(Steps changes)
        {
            var steps = new Dictionary<string, int>(Steps);
            foreach (KeyValuePair<string, int> change in changes ?? throw new ArgumentNullException(nameof(changes)))
            {
                steps[change.Key] = change.Value;
            }

            return new PolicyLevels(Ranges, steps) { Start = Start };
        }
    }
}
