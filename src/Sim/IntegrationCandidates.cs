using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal static class IntegrationCandidates
    {
        public static IReadOnlyList<Candidate> Build(ModelSet models, string countryId, double capital)
        {
            if (models.Focus == null)
            {
                return Array.Empty<Candidate>();
            }

            ProvinceLife life = models.Focus.Life;
            string? target = PickProvince(models.War.Map, life, countryId);
            if (target == null)
            {
                return Array.Empty<Candidate>();
            }

            return Options(models.Focus.Rules.Life, life.Integration.ReadPolicy(target), target, capital);
        }

        public static bool SetPolicy(ModelSet models, Government government, string countryId, IntegrationMove move)
        {
            if (models.Focus == null)
            {
                return false;
            }

            ProvinceLife life = models.Focus.Life;
            if (!CanManage(models.War.Map, life.Integration, countryId, move.ProvinceId))
            {
                return false;
            }

            if (!models.Focus.Rules.Life.IntegrationPolicies.TryGetValue(move.PolicyId, out var policy))
            {
                return false;
            }

            bool unchanged = life.Integration.ReadPolicy(move.ProvinceId) == move.PolicyId;
            if (unchanged || !government.TrySpend(policy.CapitalCost, CapitalReasons.Integration))
            {
                return false;
            }

            life.Integration.SetPolicy(move.ProvinceId, move.PolicyId);
            return true;
        }

        private static string? PickProvince(TerritoryMap map, ProvinceLife life, string countryId)
        {
            string? best = null;
            double highest = -1.0;
            foreach (string id in map.HeldBy(countryId).OrderBy(item => item, StringComparer.Ordinal))
            {
                if (!CanManage(map, life.Integration, countryId, id))
                {
                    continue;
                }

                double pressure = life.Separatism(id);
                if (pressure > highest)
                {
                    highest = pressure;
                    best = id;
                }
            }

            return best;
        }

        private static bool CanManage(TerritoryMap map, ProvinceIntegrationBook book, string countryId, string id)
        {
            return map.Controller(id) == countryId
                && (map.IsOccupied(id) || (map.Owner(id) == countryId && book.IsForeignAnnexed(id, map, countryId)));
        }

        private static List<Candidate> Options(ProvinceLifeRules rules, string current, string target, double capital)
        {
            var list = new List<Candidate> { Candidate.Keep };
            foreach (string policyId in rules.IntegrationPolicyOrder)
            {
                if (policyId == current)
                {
                    continue;
                }

                IntegrationPolicyRule policy = rules.IntegrationPolicy(policyId);
                if (policy.CapitalCost > capital)
                {
                    continue;
                }

                var move = new IntegrationMove(target, policyId);
                var edit = new PolicyEdit(new Dictionary<string, int>(), null).WithIntegration(move);
                string subject = "integrasi " + target + " " + current + " → " + policyId;
                var label = new CandidateLabel(CandidateKind.Integration, subject, 0.0, new List<LeverMove>());
                list.Add(new Candidate(label, edit, policy.CapitalCost, 0));
            }

            return list;
        }
    }
}
