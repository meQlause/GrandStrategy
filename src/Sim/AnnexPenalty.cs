using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal static class AnnexPenalty
    {
        private const string ModifierSource = "aneksasi";

        public static void Apply(WarField field, IReadOnlyList<ProvinceChange> changes)
        {
            AnnexationRules rules = field.Rules.Annexation;
            if (!rules.IsActive || changes.Count == 0)
            {
                return;
            }

            foreach (IGrouping<string, ProvinceChange> group in changes.GroupBy(item => item.ToId))
            {
                var annexed = group.Select(item => item.ProvinceId).ToList();
                ApplyFor(field, rules, group.Key, annexed);
            }
        }

        public static void Monthly(WarField field)
        {
            AnnexationRules rules = field.Rules.Annexation;
            if (!rules.IsActive || field.AnnexBurden.Count == 0)
            {
                return;
            }

            foreach (Country country in field.Countries.Values)
            {
                string id = country.CountryId;
                double burden = field.AnnexBurden.GetValueOrDefault(id);
                ApplyStabilityModifier(country, burden);
                ChargeIntegration(country, rules, burden);
            }
        }

        public static void Clear(WarField field, string countryId)
        {
            UpdateBurden(field, countryId, 0.0);
        }

        public static void DecayYear(WarField field)
        {
            AnnexationRules rules = field.Rules.Annexation;
            if (!rules.IsActive || field.AnnexBurden.Count == 0)
            {
                return;
            }

            foreach (string id in field.AnnexBurden.Keys.ToList())
            {
                double next = Math.Max(0.0, field.AnnexBurden[id] - rules.Stability.DecayPerYear);
                UpdateBurden(field, id, next);
            }
        }

        private static void ApplyFor(WarField field, AnnexationRules rules, string annexerId, List<string> annexed)
        {
            if (!field.Countries.TryGetValue(annexerId, out Country? annexer))
            {
                return;
            }

            int count = annexed.Count;
            annexer.Ledger.Remove(rules.Reputation.ReputationStockId, count * rules.Reputation.PerProvince);
            PenalizeRelations(field, rules.Diplomacy, annexerId, count);
            double current = field.AnnexBurden.GetValueOrDefault(annexerId);
            double next = Math.Min(rules.Stability.MaxPenalty, current + (count * rules.Stability.PerProvince));
            UpdateBurden(field, annexerId, next);
            field.OnAnnexed(annexed, annexerId, rules.Diplomacy.InitialSeparatism);
        }

        private static void PenalizeRelations(WarField field, AnnexDiplomacy diplomacy, string annexerId, int count)
        {
            double penalty = Math.Min(diplomacy.MaxRelationPenalty, count * diplomacy.RelationPerProvince);
            if (penalty <= 0.0)
            {
                return;
            }

            var cause = new RelationCause(RelationKinds.Annexation, annexerId, -penalty);
            foreach (string otherId in field.Relations.Ids.Where(id => IsLiveTarget(field, id, annexerId)))
            {
                field.Relations.Nudge(otherId, annexerId, cause);
            }
        }

        private static bool IsLiveTarget(WarField field, string otherId, string annexerId)
        {
            if (otherId == annexerId)
            {
                return false;
            }

            if (field.Map.Holds(otherId))
            {
                return true;
            }

            return field.Countries.TryGetValue(otherId, out Country? other) && other.Provinces.Count == 0;
        }

        private static void UpdateBurden(WarField field, string countryId, double burden)
        {
            if (burden <= 0.0)
            {
                field.AnnexBurden.Remove(countryId);
            }
            else
            {
                field.AnnexBurden[countryId] = burden;
            }

            if (field.Countries.TryGetValue(countryId, out Country? country))
            {
                ApplyStabilityModifier(country, burden);
            }
        }

        private static void ApplyStabilityModifier(Country country, double burden)
        {
            country.Modifiers.RemoveSource(ModifierSource);
            if (burden > 0.0)
            {
                double factor = Math.Max(0.0, 1.0 - burden);
                country.Modifiers.Put(new Modifier(ModifierSource, SocietyKeys.Stability, factor, 0.0));
            }
        }

        private static void ChargeIntegration(Country country, AnnexationRules rules, double burden)
        {
            if (burden <= 0.0 || rules.Reputation.CostPerProvince <= 0.0 || rules.Stability.PerProvince <= 0.0)
            {
                return;
            }

            double provinces = burden / rules.Stability.PerProvince;
            double monthly = provinces * rules.Reputation.CostPerProvince / TickScheduler.MonthsPerYear;
            country.Ledger.Remove(rules.Reputation.MoneyStockId, monthly);
        }
    }
}
