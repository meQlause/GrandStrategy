using System;
using System.Collections.Generic;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Society
{
    internal static class SocietyView
    {
        public static Dictionary<string, double> Levels(Country country, SocietyState state, double unemployment)
        {
            double security = Math.Clamp(country.Modifiers.Resolve(AiKeys.UbiSecurityTarget, 0.0), 0.0, 1.0);
            double employment = 1.0 - (unemployment * (1.0 - security));
            var levels = new Dictionary<string, double>();
            foreach (string id in state.Levels.Keys)
            {
                bool isJobs = id == SocietyKeys.Jobs;
                levels[id] = isJobs ? employment : country.Coverage.Average(id);
            }

            return levels;
        }

        public static double Aim(Country country, Amounts power, Amounts satisfaction, IdentityRules identity)
        {
            double raw = StabilityRule.Target(power, satisfaction);
            double sensitivity = identity.Get(IdentityKeys.Stability);
            if (sensitivity > 0.0 && !country.Identity.IsEmpty)
            {
                raw = Math.Max(0.0, 1.0 - ((1.0 - raw) * (1.0 + (country.Identity.Diversity * sensitivity))));
            }

            return country.Modifiers.Resolve(SocietyKeys.Stability, raw);
        }

        public static List<Contribution> Parts(Amounts power, Amounts satisfaction, StabilityBlend blend)
        {
            var parts = new List<Contribution>
            {
                new Contribution(string.Empty, SocietyKeys.Base, (1.0 - blend.Share) * blend.Previous),
            };
            foreach (KeyValuePair<string, double> weight in power)
            {
                double part = blend.Share * weight.Value * satisfaction[weight.Key];
                parts.Add(new Contribution(weight.Key, SocietyKeys.Satisfaction, part));
            }

            double adjust = blend.Share * (blend.Target - StabilityRule.Target(power, satisfaction));
            parts.Add(new Contribution(string.Empty, SocietyKeys.Adjustment, adjust));
            return parts;
        }

        public static void Satisfy(Country country, SocietyState state, SocietyRules rules, double unemployment)
        {
            Dictionary<string, double> levels = Levels(country, state, unemployment);
            var satisfaction = new Dictionary<string, double>();
            foreach (GroupDefinition group in rules.Groups)
            {
                Aspiration hope = state.Expectations[group.GroupId];
                satisfaction[group.GroupId] = SatisfactionRule.Overall(group, levels, hope, rules.Tuning);
            }

            state.ShownSatisfaction = satisfaction;
        }
    }
}
