using System;
using System.Collections.Generic;
using GS.Core;
using GS.Data;
using GS.War;
using Book = GS.Sim.ProvinceIntegrationBook;
using Profile = GS.Sim.ProvinceProfileValues;
using ProfileAverages = System.ValueTuple<double, double, double>;
using Rules = GS.Data.ProvinceProfileRules;
using Shares = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Sim
{
    internal static class ProvinceProfileEffects
    {
        public static double EconomyFactor(Profile values, string recipeId, string focusId, Rules rules)
        {
            if (!rules.IsActive)
            {
                return 1.0;
            }

            double healthGap = values.Health - rules.Health.ProductivityRef;
            double health = Math.Max(rules.Health.MinProductivity, 1.0 + (rules.Health.ProductivityWeight * healthGap));
            double eduWeight = rules.Education.ProductionTargets.GetValueOrDefault(recipeId);
            double edu = Math.Max(0.5, 1.0 + (eduWeight * (values.Education - rules.Education.ProductionRef)));
            double urbanWeight = rules.Urbanization.AgglomerationTargets.GetValueOrDefault(recipeId);
            if (focusId == rules.Urbanization.TradeFocus)
            {
                urbanWeight += rules.Urbanization.TradeBonus;
            }

            double urbanGap = values.Urbanization - rules.Urbanization.ProductionRef;
            double urban = Math.Max(0.5, 1.0 + (urbanWeight * urbanGap));
            return health * edu * urban;
        }

        public static double RecruitFactor(Profile values, Rules rules, bool isOccupied)
        {
            if (!rules.IsActive)
            {
                return 1.0;
            }

            if (isOccupied)
            {
                return 0.0;
            }

            ProfileRecruitRules recruit = rules.Recruit;
            double youth = recruit.YouthMin + (recruit.YouthScale * values.Youth);
            double wealthDrop = Math.Max(0.0, values.Income - recruit.WealthThreshold) * recruit.WealthPenalty;
            double wealth = Math.Max(0.2, 1.0 - wealthDrop);
            double health = Math.Min(1.2, 0.5 + (0.9 * values.Health));
            double integration =
                values.Integration >= rules.CoreThreshold
                    ? 1.0
                    : recruit.IntegrationFloor + ((1.0 - recruit.IntegrationFloor) * values.Integration);
            return youth * wealth * health * integration;
        }

        public static double QualityFactor(IEnumerable<Profile> values, string qualityName, Rules rules)
        {
            if (!rules.IsActive)
            {
                return 1.0;
            }

            double total = 0.0;
            int count = 0;
            foreach (Profile item in values)
            {
                total += item.Education;
                count++;
            }

            double mean = count > 0 ? total / count : 0.5;
            ProfileRecruitRules recruit = rules.Recruit;
            return qualityName == recruit.EliteName
                ? recruit.EliteBase + (recruit.EliteEduScale * mean)
                : recruit.MassBase + (recruit.MassEduScale * mean);
        }

        public static double AnnexOutputFactor(Profile values, Rules rules)
        {
            if (!rules.IsActive)
            {
                return 1.0;
            }

            if (values.Integration >= rules.CoreThreshold)
            {
                return 1.0;
            }

            double min = rules.Recruit.OutputMin;
            return min + ((1.0 - min) * (values.Integration / Math.Max(0.01, rules.CoreThreshold)));
        }

        public static double DamageScale(ProvinceLife life, string provinceId)
        {
            Profile? values = life.Integration.ProfileOf(provinceId);
            Rules rules = life.Integration.ProfileRules;
            bool active = values != null && rules.IsActive;
            double bonus = active ? rules.Urbanization.DamageScale * values!.Urbanization : 0.0;
            return 1.0 + bonus;
        }

        public static ProfileAverages Averages(Book book, IEnumerable<string> ids, Shares people)
        {
            double weight = 0.0;
            double edu = 0.0;
            double integ = 0.0;
            double youth = 0.0;
            foreach (string id in ids)
            {
                Profile? values = book.ProfileOf(id);
                if (values == null)
                {
                    continue;
                }

                double share = people.GetValueOrDefault(id);
                weight += share;
                edu += share * values.Education;
                integ += share * values.Integration;
                youth += share * values.Youth;
            }

            return weight > 0.0 ? (edu / weight, integ / weight, youth / weight) : (0.0, 1.0, 0.0);
        }

        public static double PossessionShare(TerritoryMap map, OccupationRules terms, Book book, string provinceId)
        {
            if (!map.IsOccupied(provinceId) && book.IsCore(provinceId))
            {
                return 1.0;
            }

            double baseShare = OccupationLevy.LocalShare(map, terms, provinceId);
            Profile? profile = book.ProfileOf(provinceId);
            if (map.IsOccupied(provinceId) || profile == null)
            {
                return baseShare;
            }

            return baseShare * AnnexOutputFactor(profile, book.ProfileRules);
        }

        public static RecruitWeight RecruitWeightOf(ProvinceLife life, string provinceId, TerritoryMap map)
        {
            Profile? profile = life.Integration.ProfileOf(provinceId);
            double factor =
                profile == null
                    ? 1.0
                    : RecruitFactor(profile, life.Integration.ProfileRules, map.IsOccupied(provinceId));
            return new RecruitWeight(life.Share(provinceId), factor);
        }

        public static double QualityPowerFactor(ProvinceLife life, string countryId, TerritoryMap map, string quality)
        {
            Rules rules = life.Integration.ProfileRules;
            if (!rules.IsActive)
            {
                return 1.0;
            }

            var profiles = new List<Profile>();
            foreach (string id in map.HeldBy(countryId))
            {
                if (life.Integration.ProfileOf(id) is Profile profile)
                {
                    profiles.Add(profile);
                }
            }

            return QualityFactor(profiles, quality, rules);
        }
    }
}
