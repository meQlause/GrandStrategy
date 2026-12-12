using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Society
{
    internal sealed class StabilityTrace
    {
        private readonly SocietyRules _rules;

        public StabilityTrace(SocietyRules rules)
        {
            _rules = rules;
        }

        public List<Contribution> Compute(IReadOnlyDictionary<string, double> power, Appraisal now, Appraisal previous)
        {
            var all = new List<Contribution>();
            if (previous.Levels.Count == 0)
            {
                return all;
            }

            foreach (GroupDefinition group in _rules.Groups)
            {
                all.AddRange(Terms(group, power[group.GroupId], now, previous));
            }

            return all.OrderByDescending(item => Math.Abs(item.Delta))
                .ThenBy(item => item.GroupId, StringComparer.Ordinal)
                .ThenBy(item => item.NeedId, StringComparer.Ordinal)
                .Take(_rules.Reporting.TraceSize)
                .ToList();
        }

        private static bool IsCoverage(KeyValuePair<string, double> need)
        {
            return need.Key != SocietyKeys.LivingStandard;
        }

        private IEnumerable<Contribution> Terms(GroupDefinition group, double power, Appraisal now, Appraisal previous)
        {
            SatisfactionCurve curve = _rules.Tuning.Curve;
            double relative = 1.0 - curve.AbsoluteWeight;
            double slope = curve.AbsoluteWeight + (relative * curve.Gain);
            double total = group.NeedWeights.Values.Sum();
            foreach (KeyValuePair<string, double> need in group.NeedWeights.Where(IsCoverage))
            {
                double change = now.Levels[need.Key] - previous.Levels[need.Key];
                yield return new Contribution(group.GroupId, need.Key, power * slope * need.Value / total * change);
            }

            yield return StandardTerm(group, power, now, previous);
            double share = SatisfactionRule.StandardShare(group.NeedWeights);
            double drift =
                now.Expectations[group.GroupId].Subsistence - previous.Expectations[group.GroupId].Subsistence;
            double effect = -power * relative * curve.Gain * drift * (1.0 - share);
            yield return new Contribution(group.GroupId, SocietyKeys.Expectation, effect);
        }

        private Contribution StandardTerm(GroupDefinition group, double power, Appraisal now, Appraisal previous)
        {
            SocietyTuning tuning = _rules.Tuning;
            double after = SatisfactionRule.StandardPart(group, now.Levels, now.Expectations[group.GroupId], tuning);
            Aspiration before = previous.Expectations[group.GroupId];
            double earlier = SatisfactionRule.StandardPart(group, previous.Levels, before, tuning);
            return new Contribution(group.GroupId, SocietyKeys.LivingStandard, power * (after - earlier));
        }
    }
}
