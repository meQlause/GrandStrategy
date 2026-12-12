using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using IdSet = System.Collections.Generic.ISet<string>;
using Life = GS.Data.ProvinceLifeRules;
using PolicyLookup = System.Func<string, GS.Data.IntegrationPolicyRule?>;
using Provinces = System.Collections.Generic.IReadOnlyList<GS.Sim.ProvinceSample>;
using Shares = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Sim
{
    internal static class ProvinceMood
    {
        public static Shares Satisfy(Provinces open, Shares people, Shares initial, ProvinceLifeRules rules)
        {
            double all = open.Sum(item => people[item.ProvinceId]);
            double output = open.Sum(item => item.Output);
            double average = all > 0.0 ? output / all : 0.0;
            var satisfaction = new Shares();
            foreach (ProvinceSample item in open)
            {
                string id = item.ProvinceId;
                double local = people[id];
                double relative = Relative(item.Output, local, average);
                double crowd = Crowd(local, initial.GetValueOrDefault(id));
                double score = Compose(item.Health, relative, crowd, rules);
                if (rules.Profile.IsActive)
                {
                    score += rules.Profile.Income.SatisfactionWeight * (item.Income - 0.5);
                }

                double clamped = Math.Min(1.0, Math.Max(0.0, score));
                double sensitivity = rules.Identity.Get(IdentityKeys.Separatism);
                double factor = 1.0 + (item.CulturalMismatch * sensitivity);
                satisfaction[id] = Math.Max(0.0, 1.0 - ((1.0 - clamped) * factor));
            }

            return satisfaction;
        }

        public static void Press(Shares satisfaction, Shares pressure, Life rules, IdSet? annexed = null)
        {
            PolicyLookup lookup = id => annexed != null && annexed.Contains(id) ? IntegrationPolicyRule.Default : null;
            Press(satisfaction, pressure, rules, lookup);
        }

        public static void Press(Shares satisfaction, Shares pressure, Life rules, PolicyLookup? annexedPolicy)
        {
            foreach (KeyValuePair<string, double> item in satisfaction)
            {
                IntegrationPolicyRule? policy = annexedPolicy?.Invoke(item.Key);
                bool isAnnexed = policy != null;
                double previous = pressure.GetValueOrDefault(item.Key);
                double rate = isAnnexed
                    ? rules.SeparatismRate * rules.SeparatismAnnexedRateScale * policy!.RateScale
                    : rules.SeparatismRate;
                double threshold = AnnexThreshold(isAnnexed, rules);
                double decay = isAnnexed
                    ? rules.SeparatismDecay * rules.SeparatismAnnexedDecayScale * policy!.DecayScale
                    : rules.SeparatismDecay;
                double gain = rate * Math.Max(0.0, threshold - item.Value);
                double next = (previous * Math.Max(0.0, 1.0 - decay)) + gain;
                pressure[item.Key] = Math.Min(1.0, Math.Max(0.0, next));
            }
        }

        public static double Spread(Shares satisfaction, Shares people)
        {
            double all = satisfaction.Keys.Sum(id => people[id]);
            if (all <= 0.0)
            {
                return 0.0;
            }

            double mean = satisfaction.Sum(item => people[item.Key] * item.Value) / all;
            double variance = satisfaction.Sum(item => people[item.Key] * Math.Pow(item.Value - mean, 2.0)) / all;
            return Math.Sqrt(variance);
        }

        public static double Pressure(Shares scope, Shares pressure, Shares people)
        {
            double all = scope.Keys.Sum(id => people[id]);
            return all > 0.0 ? scope.Keys.Sum(id => people[id] * pressure.GetValueOrDefault(id)) / all : 0.0;
        }

        public static double Overstretch(int provinces, ProvinceLifeRules rules)
        {
            int extra = Math.Max(0, provinces - rules.OverstretchFreeProvinces);
            return Math.Min(rules.OverstretchMaxPenalty, extra * rules.OverstretchPerProvince);
        }

        public static double Factor(double spread, double pressure, ProvinceLifeRules rules)
        {
            return Factor(spread, pressure, 0, rules);
        }

        public static double Factor(double spread, double pressure, int provinces, ProvinceLifeRules rules)
        {
            double drag = (rules.InequalityWeight * spread) + (rules.SeparatismStability * pressure);
            drag += Overstretch(provinces, rules);
            return Math.Max(0.0, 1.0 - drag);
        }

        public static HashSet<string>? Annexed(Provinces open)
        {
            HashSet<string>? annexed = null;
            foreach (ProvinceSample item in open)
            {
                if (item.IsAnnexed)
                {
                    annexed ??= new HashSet<string>();
                    annexed.Add(item.ProvinceId);
                }
            }

            return annexed;
        }

        public static void CopySubset(Shares source, Shares target, IEnumerable<string> keys)
        {
            foreach (string id in keys)
            {
                if (source.TryGetValue(id, out double value))
                {
                    target[id] = value;
                }
            }
        }

        public static void Seed(Shares pressure, IEnumerable<string> provinceIds, double initial)
        {
            if (initial <= 0.0)
            {
                return;
            }

            foreach (string id in provinceIds)
            {
                pressure[id] = Math.Min(1.0, Math.Max(pressure.GetValueOrDefault(id), initial));
            }
        }

        private static double AnnexThreshold(bool isAnnexed, ProvinceLifeRules rules)
        {
            return isAnnexed && rules.SeparatismAnnexedThreshold >= 0.0
                ? rules.SeparatismAnnexedThreshold
                : rules.SeparatismThreshold;
        }

        private static double Relative(double output, double local, double average)
        {
            double perCapita = local > 0.0 ? output / local : 0.0;
            return average > 0.0 ? perCapita / average : 1.0;
        }

        private static double Crowd(double local, double initial)
        {
            return initial > 0.0 ? Math.Max(0.0, (local / initial) - 1.0) : 0.0;
        }

        private static double Compose(double health, double relative, double crowd, ProvinceLifeRules rules)
        {
            double value = rules.SatisfactionBase + (rules.SatisfactionOutput * (relative - 1.0));
            value -= (rules.SatisfactionCrowding * crowd) + (rules.SatisfactionDamage * (1.0 - health));
            return Math.Min(1.0, Math.Max(0.0, value));
        }
    }
}
