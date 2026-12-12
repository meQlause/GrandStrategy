using System;
using System.Collections.Generic;
using System.Linq;
using Levels = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class MigrationPull
    {
        public MigrationPull(IReadOnlyDictionary<string, double> weights)
        {
            Weights = weights;
        }

        public IReadOnlyDictionary<string, double> Weights { get; }

        public MigrationAppeal Appeal(Levels origin, Levels destination, MigrationTie tie)
        {
            Levels from = origin ?? throw new ArgumentNullException(nameof(origin));
            Levels into = destination ?? throw new ArgumentNullException(nameof(destination));
            MigrationTie link = tie ?? throw new ArgumentNullException(nameof(tie));
            var parts = new Dictionary<string, double>();
            foreach (KeyValuePair<string, double> weight in Weights)
            {
                parts[weight.Key] = weight.Value * Part(weight.Key, from, into, link);
            }

            KeyValuePair<string, double> top = parts
                .OrderByDescending(item => item.Value)
                .ThenBy(item => item.Key, StringComparer.Ordinal)
                .First();
            return new MigrationAppeal(parts.Values.Sum(), top.Key);
        }

        private static double Part(string key, Levels origin, Levels destination, MigrationTie tie)
        {
            if (key == ActorKeys.Relation)
            {
                return tie.Relation;
            }

            if (key == MigrationKeys.Distance)
            {
                return -tie.Distance;
            }

            double sum = destination[key] + origin[key];
            return sum > 0.0 ? (destination[key] - origin[key]) / sum : 0.0;
        }
    }
}
