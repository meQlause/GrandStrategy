using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Society
{
    internal static class SatisfactionRule
    {
        private static readonly string[] NotCoverage =
        {
            SocietyKeys.LivingStandard,
            SocietyKeys.Jobs,
            SocietyKeys.AfterTax,
            SocietyKeys.Integration,
        };

        public static double Fulfilment(Amounts weights, Amounts levels)
        {
            double total = 0.0;
            double sum = 0.0;
            foreach (KeyValuePair<string, double> weight in weights)
            {
                bool isStandard = weight.Key == SocietyKeys.LivingStandard;
                total += isStandard ? 0.0 : weight.Value;
                sum += isStandard ? 0.0 : weight.Value * levels[weight.Key];
            }

            return total > 0.0 ? sum / total : 0.0;
        }

        public static double Satisfaction(double fulfilment, double expectation, SocietyTuning tuning)
        {
            SatisfactionCurve curve = tuning.Curve;
            double relative = 0.5 + (curve.Gain * (fulfilment - expectation));
            double mixed = (curve.AbsoluteWeight * fulfilment) + ((1.0 - curve.AbsoluteWeight) * relative);
            return Math.Min(1.0, Math.Max(0.0, mixed));
        }

        public static double Standard(double level, double expectation, SocietyTuning tuning)
        {
            SatisfactionCurve curve = tuning.Curve;
            double relative = 1.0 / (1.0 + Math.Pow(level / expectation, -curve.Gain));
            double absolute = level / (level + curve.StandardHalf);
            return (curve.AbsoluteWeight * absolute) + ((1.0 - curve.AbsoluteWeight) * relative);
        }

        public static double Drift(double expectation, double fulfilment, double rate)
        {
            return expectation + (rate * (fulfilment - expectation));
        }

        public static double StandardShare(Amounts weights)
        {
            double total = 0.0;
            foreach (double weight in weights.Values)
            {
                total += weight;
            }

            return weights.TryGetValue(SocietyKeys.LivingStandard, out double share) ? share / total : 0.0;
        }

        public static double Floor(Amounts weights, Amounts levels)
        {
            double floor = 1.0;
            foreach (string need in weights.Keys)
            {
                bool isCoverage = !NotCoverage.Contains(need);
                floor = isCoverage ? Math.Min(floor, levels[need]) : floor;
            }

            return floor;
        }

        public static double StandardPart(GroupDefinition group, Amounts levels, Aspiration hope, SocietyTuning tuning)
        {
            Amounts weights = group.NeedWeights;
            double share = StandardShare(weights);
            if (share <= 0.0)
            {
                return 0.0;
            }

            double level = Standard(levels[SocietyKeys.LivingStandard], hope.Standard, tuning);
            return share * level * Floor(weights, levels);
        }

        public static double Overall(GroupDefinition group, Amounts levels, Aspiration hope, SocietyTuning tuning)
        {
            Amounts weights = group.NeedWeights;
            double fulfilment = Fulfilment(weights, levels);
            double basic = Satisfaction(fulfilment, hope.Subsistence, tuning);
            return ((1.0 - StandardShare(weights)) * basic) + StandardPart(group, levels, hope, tuning);
        }

        public static Aspiration Adapt(GroupDefinition group, Amounts levels, Aspiration hope, SocietyTuning tuning)
        {
            double fulfilment = Fulfilment(group.NeedWeights, levels);
            double subsistence = Drift(hope.Subsistence, fulfilment, tuning.AdaptationRate);
            bool hasStandard = group.NeedWeights.ContainsKey(SocietyKeys.LivingStandard);
            double target = hasStandard ? levels[SocietyKeys.LivingStandard] : hope.Standard;
            return new Aspiration(subsistence, Drift(hope.Standard, target, tuning.StandardRate));
        }
    }
}
