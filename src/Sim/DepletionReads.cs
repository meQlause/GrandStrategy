using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Sim
{
    internal sealed partial class DepletionStep
    {
        public IReadOnlyDictionary<string, double> ReadParts(string countryId)
        {
            var parts = new Dictionary<string, double>();
            if (!_remaining.TryGetValue(countryId, out Dictionary<string, double>? left))
            {
                return parts;
            }

            foreach (string id in _rules.Entries.Select(entry => entry.RecipeId))
            {
                double start = _initial[countryId].GetValueOrDefault(id);
                if (start > 0.0)
                {
                    parts[id] = Math.Clamp(left.GetValueOrDefault(id) / start, 0.0, 1.0);
                }
            }

            return parts;
        }
    }
}
