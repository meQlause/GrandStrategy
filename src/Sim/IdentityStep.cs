using System;
using System.Collections.Generic;
using GS.Core;
using GS.Society;

namespace GS.Sim
{
    internal static class IdentityStep
    {
        public static SocietyContext SocietyContext(Country country, ModelSet models, bool isReformist)
        {
            string id = country.CountryId;
            FiscalPolicy policy = models.Finance.Policy(id);
            IReadOnlyDictionary<string, int> steps = policy.Steps;
            SocietyReading society = models.Society.Read(id);
            double liberty = steps.ContainsKey(GovernanceKeys.CivilLiberty)
                ? policy.Levers().GetValueOrDefault(GovernanceKeys.CivilLiberty, 0.5)
                : 1.0 - society.Direction;
            int bureauStep = steps.GetValueOrDefault(GovernanceKeys.Bureaucracy);
            double bureaucracy = models.Content.World.Politics.Actors.Bureaucracy.CapacityLevel(bureauStep);
            string militaryGroup = models.Content.World.Politics.Society.Rules.DirectionDrift.MilitaryGroupId;
            double military = string.IsNullOrEmpty(militaryGroup)
                ? 0.0
                : society.Power.GetValueOrDefault(militaryGroup);
            return new SocietyContext
            {
                CivilLiberty = liberty,
                Bureaucracy = bureaucracy,
                Automation = AiStep.AutomationLevel(country, models, models.Research),
                IsReformist = isReformist,
                MilitaryPowerShare = military,
            };
        }

        public static void ApplyEthics(Country country, ModelSet models)
        {
            IdentityRules rules = models.Content.Identity;
            double weight = rules.Get(IdentityKeys.Ethics);
            if (weight <= 0.0 || rules.EthicsTriggers.Count == 0 || models.Research == null)
            {
                country.Modifiers.RemoveSource(IdentityKeys.EthicsSource);
                return;
            }

            double religious = country.Identity.ReligiousShare(rules.SecularReligionId);
            int active = ActiveTriggers(country.CountryId, rules, models.Research);
            if (religious <= 0.0 || active <= 0)
            {
                country.Modifiers.RemoveSource(IdentityKeys.EthicsSource);
                return;
            }

            double scale = (double)active / rules.EthicsTriggers.Count;
            double penalty = Math.Clamp(weight * religious * scale, 0.0, 1.0);
            country.Modifiers.Put(new Modifier(IdentityKeys.EthicsSource, SocietyKeys.Stability, 1.0, -penalty));
        }

        private static int ActiveTriggers(string countryId, IdentityRules rules, ResearchStep research)
        {
            int count = 0;
            foreach (EthicsTrigger trigger in rules.EthicsTriggers)
            {
                if (research.Tier(countryId, trigger.BranchId) >= trigger.MinTier)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
