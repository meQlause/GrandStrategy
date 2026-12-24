using System;
using System.Collections.Generic;
using Links = System.Collections.Generic.IReadOnlyDictionary<string, string>;

namespace GS.Core
{
    public sealed class ResponseRules
    {
        private readonly double _cut;
        private readonly double _rise;
        private readonly double _min;
        private readonly double _max;

        public ResponseRules(Links recipes, (double Cut, double Rise) pace, double min, double max)
        {
            Recipes = recipes;
            _cut = pace.Cut;
            _rise = pace.Rise;
            _min = min;
            _max = max;
        }

        public static ResponseRules None { get; } =
            new ResponseRules(new Dictionary<string, string>(), (0.0, 0.0), 1.0, 1.0);

        public Links Recipes { get; }

        public double Factor(double target, double held)
        {
            if (target <= 0.0)
            {
                return _min;
            }

            double pace = held > target ? _cut : _rise;
            return held > 0.0 ? Math.Clamp(Math.Pow(target / held, pace), _min, _max) : _max;
        }
    }
}
