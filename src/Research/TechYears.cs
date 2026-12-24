using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    internal sealed class TechYears
    {
        private readonly IReadOnlyDictionary<string, TechDefinition> _definitions;
        private readonly Dictionary<string, double> _settled = new Dictionary<string, double>();

        public TechYears(IReadOnlyDictionary<string, TechDefinition> definitions)
        {
            _definitions = definitions;
        }

        public double YearOf(string techId)
        {
            if (_settled.TryGetValue(techId, out double known))
            {
                return known;
            }

            TechDefinition definition = _definitions[techId];
            _settled[techId] = definition.Year;
            double year = definition.Year;
            foreach (IReadOnlyList<string> group in definition.Needs.Where(item => item.Count > 0))
            {
                year = Math.Max(year, group.Min(YearOf) + 1.0);
            }

            _settled[techId] = year;
            return year;
        }
    }
}
