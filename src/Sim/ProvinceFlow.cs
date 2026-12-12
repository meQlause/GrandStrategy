using System;
using System.Collections.Generic;
using System.Linq;
using GS.Data;
using Provinces = System.Collections.Generic.IReadOnlyList<GS.Sim.ProvinceSample>;
using Shares = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Sim
{
    internal static class ProvinceFlow
    {
        public static double Migrate(Provinces open, Shares people, ProvinceLifeRules rules)
        {
            return Migrate(open, people, rules, null);
        }

        public static double Migrate(Provinces open, Shares people, ProvinceLifeRules rules, Shares? inflows)
        {
            var pulls = open.ToDictionary(item => item.ProvinceId, item => Pull(item, rules));
            var outflow = open.ToDictionary(item => item.ProvinceId, item => Outflow(item, people, pulls, rules));
            double total = outflow.Values.Sum();
            double weight = open.Sum(item => people[item.ProvinceId] * pulls[item.ProvinceId]);
            double all = open.Sum(item => people[item.ProvinceId]);
            foreach (string id in open.Select(item => item.ProvinceId))
            {
                double share = Share(weight, all, people[id] * pulls[id], people[id]);
                double net = (total * share) - outflow[id];
                people[id] += net;
                if (inflows != null)
                {
                    inflows[id] = net > 0.0 && people[id] > 0.0 ? net / people[id] : 0.0;
                }
            }

            return total;
        }

        private static double Outflow(ProvinceSample item, Shares people, Shares pulls, ProvinceLifeRules rules)
        {
            return people[item.ProvinceId] * rules.OutflowRate * (1.0 - pulls[item.ProvinceId]);
        }

        private static double Pull(ProvinceSample item, ProvinceLifeRules rules)
        {
            double attraction = rules.Pulls.GetValueOrDefault(item.FocusId);
            if (rules.Profile.IsActive)
            {
                double weight = rules.Profile.Income.MigrationWeight;
                attraction = (attraction * (1.0 - weight)) + (item.Income * weight);
            }

            return Math.Min(1.0, Math.Max(0.0, attraction * item.Health));
        }

        private static double Share(double weight, double all, double attracted, double people)
        {
            if (weight > 0.0)
            {
                return attracted / weight;
            }

            return all > 0.0 ? people / all : 0.0;
        }
    }
}
