using System;
using System.Collections.Generic;
using GS.Core;
using GS.Data;
using Life = GS.Data.ProvinceLifeRules;
using Profile = GS.Sim.ProvinceProfileValues;
using Rules = GS.Data.ProvinceProfileRules;
using ValuesMap = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal static class ProvinceProfileStep
    {
        public static Profile Initial(Province province, Rules rules)
        {
            string terrain = province.Terrain;
            return new Profile
            {
                Education = Terrain(rules.Education.Initial, terrain, rules.Education.Base),
                Income = Terrain(rules.Income.Initial, terrain, rules.Education.Base),
                Health = Terrain(rules.Health.Initial, terrain, rules.Health.Base),
                Urbanization = Terrain(rules.Urbanization.Initial, terrain, rules.Urbanization.Base),
                Youth = Terrain(rules.Youth.Initial, terrain, rules.Youth.Base),
                Integration = 1.0,
            };
        }

        public static Profile Update(ProvinceSample sample, Country country, Profile current, Life life)
        {
            Rules rules = life.Profile;
            if (!rules.IsActive)
            {
                return current;
            }

            Profile next = current.Clone();
            next.Health = NextHealth(sample, country, current.Health, rules);
            next.Education = NextEducation(sample, country, next, rules);
            next.Urbanization = NextUrbanization(sample, current.Urbanization, rules);
            next.Income = NextIncome(sample, next, rules);
            next.Youth = NextYouth(sample, next, rules);
            next.Integration = NextIntegration(sample, next, life);
            return next;
        }

        public static ProvinceProfileReading Read(string provinceId, string policyId, Profile values, Rules rules)
        {
            return new ProvinceProfileReading
            {
                ProvinceId = provinceId,
                Education = values.Education,
                EducationLevel = rules.LevelName(values.Education, rules.EducationLevels),
                Income = values.Income,
                IncomeLevel = rules.LevelName(values.Income, rules.IncomeLevels),
                Health = values.Health,
                HealthLevel = rules.LevelName(values.Health, rules.HealthLevels),
                Urbanization = values.Urbanization,
                UrbanizationLevel = rules.LevelName(values.Urbanization, rules.UrbanizationLevels),
                Youth = values.Youth,
                YouthLevel = rules.LevelName(values.Youth, rules.YouthLevels),
                Integration = values.Integration,
                IntegrationStage = rules.StageName(values.Integration),
                ProvinceClass = rules.ClassName(Composite(values, rules.ClassWeights)),
                IntegrationPolicy = policyId,
            };
        }

        private static double NextHealth(ProvinceSample sample, Country country, double current, Rules rules)
        {
            ProfileHealthRules health = rules.Health;
            double perCapita = sample.Population > 0.0 ? country.Ledger.Get(health.StockId) / sample.Population : 0.0;
            double norm = perCapita > 0.0 ? perCapita / (perCapita + health.Half) : 0.0;
            double baseTarget = health.Base + ((1.0 - health.Base) * norm);
            double damage = 1.0 - (health.DamageWeight * (1.0 - sample.Health));
            return Step(current, Clamp(baseTarget * damage), health.Rate);
        }

        private static double NextEducation(ProvinceSample sample, Country country, Profile next, Rules rules)
        {
            ProfileEducationRules edu = rules.Education;
            double perCapita = sample.Population > 0.0 ? country.Ledger.Get(edu.StockId) / sample.Population : 0.0;
            double norm = perCapita > 0.0 ? perCapita / (perCapita + edu.Half) : 0.0;
            double focus = sample.FocusId == edu.FocusId ? edu.FocusBonus : 0.0;
            double raw = (edu.Base + ((1.0 - edu.Base) * norm) + focus) * (0.5 + (0.5 * next.Health));
            double target = Clamp(raw - ((1.0 - sample.Health) * edu.DamagePenalty));
            return Step(next.Education, target, edu.Rate);
        }

        private static double NextUrbanization(ProvinceSample sample, double current, Rules rules)
        {
            ProfileUrbanRules urban = rules.Urbanization;
            double density = sample.InitialShare > 0.0 ? sample.LocalShare / sample.InitialShare : 1.0;
            double focus = urban.FocusBonuses.GetValueOrDefault(sample.FocusId);
            double target = Clamp((urban.Base + (urban.DensityScale * (density - 1.0)) + focus) * sample.Health);
            return Step(current, target, urban.Rate);
        }

        private static double NextIncome(ProvinceSample sample, Profile next, Rules rules)
        {
            ProfileIncomeRules income = rules.Income;
            double perCapita = sample.LocalShare > 0.0 ? sample.Output / sample.LocalShare : 0.0;
            double relative = sample.AverageOutput > 0.0 ? perCapita / sample.AverageOutput : 1.0;
            double norm = relative > 0.0 ? relative / (relative + income.Half) : 0.0;
            double healthPart = income.HealthFloor + ((1.0 - income.HealthFloor) * next.Health);
            double integPart = income.IntegrationFloor + ((1.0 - income.IntegrationFloor) * next.Integration);
            return Step(next.Income, Clamp(norm * healthPart * integPart), income.Rate);
        }

        private static double NextYouth(ProvinceSample sample, Profile next, Rules rules)
        {
            ProfileYouthRules youth = rules.Youth;
            double drag = (youth.EducationWeight * next.Education) + (youth.UrbanizationWeight * next.Urbanization);
            double inflow = youth.MigrationBonus * Math.Min(1.0, sample.InflowShare);
            return Step(next.Youth, Clamp(youth.Base - drag + inflow), youth.Rate);
        }

        private static double NextIntegration(ProvinceSample sample, Profile next, Life life)
        {
            if (sample.IsOccupied || !sample.IsAnnexed || next.Integration >= life.Profile.CoreThreshold)
            {
                return next.Integration;
            }

            IntegrationPolicyRule policy = life.IntegrationPolicy(sample.PolicyId);
            return Math.Min(1.0, next.Integration + (policy.IntegrationRate * next.Health));
        }

        private static double Composite(Profile values, ValuesMap weights)
        {
            return (weights.GetValueOrDefault("edukasi") * values.Education)
                + (weights.GetValueOrDefault("pendapatan") * values.Income)
                + (weights.GetValueOrDefault("kesehatan") * values.Health)
                + (weights.GetValueOrDefault("urbanisasi") * values.Urbanization);
        }

        private static double Terrain(ValuesMap map, string terrain, double fallback)
        {
            return Clamp(map.TryGetValue(terrain, out double value) ? value : fallback);
        }

        private static double Step(double current, double target, double rate)
        {
            return Clamp(current + ((target - current) * rate));
        }

        private static double Clamp(double value)
        {
            return Math.Min(1.0, Math.Max(0.0, value));
        }
    }
}
