using System;
using System.Collections.Generic;
using GS.Core;
using GS.Research;
using Catalog = GS.Research.ResearchCatalog;

namespace GS.Sim
{
    internal static class AiStep
    {
        public static double ResearchBoost(Country country, ResearchState state, Catalog catalog, AiRules? rules)
        {
            if (rules == null || !rules.IsActive)
            {
                return 0.0;
            }

            ResearchBranch? branch = catalog.Branch(rules.Stocks.BranchId);
            int tier = branch?.Tier(state) ?? 0;
            double compute = country.Ledger.Get(rules.Stocks.ComputeStock);
            double workers = country.Ledger.Get(rules.Stocks.WorkerStock);
            return rules.ResearchBonus(tier, compute, workers);
        }

        public static void ApplyDecay(Country country, AiRules rules)
        {
            if (!rules.IsActive)
            {
                return;
            }

            Decay(country.Ledger, rules.Stocks.ChipStock, rules.Tuning.ChipObsolescencePerYear);
            Decay(country.Ledger, rules.Stocks.ComputeStock, rules.Tuning.ComputeDecayPerYear);
        }

        public static void ApplyModifiers(Country country, ModelSet models)
        {
            AiRules rules = models.Content.AiRules;
            if (!rules.IsActive)
            {
                return;
            }

            IReadOnlyDictionary<string, int> steps = models.Finance.Policy(country.CountryId).Steps;
            ApplyProgram(country, rules, steps.GetValueOrDefault(AiKeys.ProgramLever));
            ApplyUbi(country, rules, steps.GetValueOrDefault(AiKeys.UbiLever));
            int tier = models.Research?.Tier(country.CountryId, rules.Stocks.BranchId) ?? 0;
            double compute = country.Ledger.Get(rules.Stocks.ComputeStock);
            double workers = country.Ledger.Get(rules.Stocks.WorkerStock);
            ApplyAutomation(country, rules, tier, compute);
            ApplyMilitary(country, rules, tier, rules.ComputeFactor(compute, workers));
        }

        public static double AutomationLevel(Country country, ModelSet models, ResearchStep? research)
        {
            AiRules rules = models.Content.AiRules;
            if (!rules.IsActive)
            {
                return 0.0;
            }

            int tier = research?.Tier(country.CountryId, rules.Stocks.BranchId) ?? 0;
            double compute = country.Ledger.Get(rules.Stocks.ComputeStock);
            double workers = country.Ledger.Get(rules.Stocks.WorkerStock);
            return rules.LaborCut(tier, compute, workers);
        }

        private static void Decay(StockLedger ledger, string stockId, double perYear)
        {
            if (perYear <= 0.0)
            {
                return;
            }

            double stock = ledger.Get(stockId);
            if (stock <= 0.0)
            {
                return;
            }

            double monthly = 1.0 - Math.Pow(1.0 - perYear, 1.0 / TickScheduler.MonthsPerYear);
            ledger.Remove(stockId, stock * monthly);
        }

        private static void ApplyProgram(Country country, AiRules rules, int programStep)
        {
            double factor = rules.ProgramCapacityFactor(programStep);
            country.Modifiers.Put(new Modifier(AiKeys.ProgramSource, rules.Stocks.ChipRecipe, factor, 0.0));
            country.Modifiers.Put(new Modifier(AiKeys.ProgramSource, rules.Stocks.DataCenterRecipe, factor, 0.0));
        }

        private static void ApplyUbi(Country country, AiRules rules, int ubiStep)
        {
            double security = rules.UbiWorkSecurity(ubiStep);
            country.Modifiers.Put(new Modifier(AiKeys.UbiSource, AiKeys.UbiSecurityTarget, 1.0, security));
        }

        private static void ApplyAutomation(Country country, AiRules rules, int tier, double compute)
        {
            double workers = country.Ledger.Get(rules.Stocks.WorkerStock);
            double output = 1.0 + rules.OutputBonus(tier, compute, workers);
            double workerScale = rules.WorkerScale(tier, compute, workers);
            IReadOnlyList<string> targets = rules.Tuning.EconomyTargets;
            for (int index = 0; index < targets.Count; index++)
            {
                country.Modifiers.Put(new Modifier(AiKeys.AutomationSource, targets[index], output, 0.0));
            }

            country.Modifiers.Put(new Modifier(AiKeys.AutomationSource, AiKeys.WorkerScale, workerScale, 0.0));
        }

        private static void ApplyMilitary(Country country, AiRules rules, int tier, double factor)
        {
            AiMilitaryRules military = rules.Military;
            if (!military.IsActive || tier < military.MinTier || factor <= 0.0)
            {
                country.Modifiers.RemoveSource(AiKeys.MilitarySource);
                return;
            }

            double production = 1.0 + (military.ProductionBonus * factor);
            for (int index = 0; index < military.Recipes.Count; index++)
            {
                country.Modifiers.Put(new Modifier(AiKeys.MilitarySource, military.Recipes[index], production, 0.0));
            }

            double power = 1.0 + (military.PowerBonus * factor);
            country.Modifiers.Put(new Modifier(AiKeys.MilitarySource, MilitaryKeys.QualityPower, power, 0.0));
        }
    }
}
