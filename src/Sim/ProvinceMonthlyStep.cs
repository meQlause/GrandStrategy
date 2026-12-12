using System;
using System.Collections.Generic;
using GS.Core;
using GS.Data;
using Ids = System.Collections.Generic.IEnumerable<string>;
using IdSet = System.Collections.Generic.HashSet<string>;
using Policy = GS.Data.IntegrationPolicyRule;
using Shares = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Sim
{
    internal static class ProvinceMonthlyStep
    {
        public static double Campus(Country country, ProvinceSample item, double people, ProvinceLifeRules rules)
        {
            if (item.FocusId != rules.CampusFocus)
            {
                return 0.0;
            }

            double scale = 1.0;
            if (rules.Profile.IsActive)
            {
                ProfileEducationRules edu = rules.Profile.Education;
                scale = edu.CampusBase + (edu.CampusScale * item.Education);
            }

            double amount = people * rules.CampusRate * scale;
            country.Ledger.Add(rules.CampusStock, amount);
            return amount;
        }

        public static double Tourism(Country country, ProvinceSample item, double people, ProvinceLifeRules rules)
        {
            if (item.FocusId != rules.TourismFocus)
            {
                return 0.0;
            }

            double factor = item.IsAtWar ? 1.0 - rules.TourismWarDrop : 1.0;
            double amount = people * rules.TourismRate * factor;
            country.Ledger.Add(rules.TourismStock, amount);
            country.Ledger.Add(rules.ReputationStock, people * rules.ReputationRate * factor);
            return amount;
        }

        public static void Garrison(Country country, ProvinceSample item, ProvinceLifeRules rules, Policy policy)
        {
            double resistance = 1.0 + (item.CulturalMismatch * rules.Identity.Get(IdentityKeys.Occupation));
            double troopScale = item.IsOccupied ? policy.GarrisonScale : Math.Max(0.0, policy.GarrisonScale - 1.0);
            troopScale *= resistance;
            if (troopScale > 0.0)
            {
                double troops = country.Ledger.Get(rules.GarrisonStock);
                double drain = troops * rules.GarrisonRate * troopScale / TickScheduler.MonthsPerYear;
                country.Ledger.Remove(rules.GarrisonStock, drain);
            }

            if (!item.IsOccupied && !item.IsAnnexed)
            {
                return;
            }

            if (policy.MoneyCost > 0.0)
            {
                country.Ledger.Remove(rules.TourismStock, policy.MoneyCost * resistance / TickScheduler.MonthsPerYear);
            }

            if (policy.ReputationDrain > 0.0)
            {
                country.Ledger.Remove(rules.ReputationStock, policy.ReputationDrain / TickScheduler.MonthsPerYear);
            }
        }

        public static void Accumulate(Shares totals, string countryId, double amount)
        {
            if (amount > 0.0)
            {
                totals[countryId] = totals.GetValueOrDefault(countryId) + amount;
            }
        }

        public static List<string> Alarms(Ids ids, Shares pressure, IdSet alarmed, ProvinceLifeRules rules)
        {
            var raised = new List<string>();
            foreach (string id in ids)
            {
                double value = pressure.GetValueOrDefault(id);
                if (value >= rules.SeparatismTrigger && alarmed.Add(id))
                {
                    raised.Add(id);
                }
                else if (value < rules.SeparatismRelease)
                {
                    alarmed.Remove(id);
                }
            }

            return raised;
        }
    }
}
