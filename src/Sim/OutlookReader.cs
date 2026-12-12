using System;
using System.Collections.Generic;
using GS.Actors;
using GS.Core;
using GS.Economy;
using GS.Society;
using Assets = System.Collections.Generic.IEnumerable<GS.Core.AssetValue>;
using Levels = System.Collections.Generic.Dictionary<string, double>;
using Pick = System.Func<GS.Actors.Outlook, System.Collections.Generic.IReadOnlyDictionary<string, double>>;

namespace GS.Sim
{
    internal static class OutlookReader
    {
        public static Levels Metrics(Country country, MetricInputs inputs, Assets assets)
        {
            SocietyReading society = inputs.Society;
            FinanceReading finance = inputs.Finance;
            var metrics = new Levels
            {
                { SocietyKeys.Stability, society.Stability },
                { SocietyKeys.LivingStandard, LivingStandard(country, finance.LivingStandard, inputs.StandardHalf) },
                { ActorKeys.DebtToOutput, DebtMetric(finance, inputs) },
                { ActorKeys.Trust, finance.Trust },
                { ActorKeys.Relation, inputs.Relation },
                { ActorKeys.Territory, inputs.Territory },
                { ActorKeys.Hostility, inputs.Hostility },
                { ActorKeys.DefenseAid, inputs.DefenseAid },
                { ActorKeys.Research, ResearchLevel(inputs, finance.Output) },
                { ActorKeys.Military, MilitaryLevel(country, inputs) },
                { ActorKeys.SanctionLeverage, inputs.SanctionLeverage },
                { GovernanceKeys.CapacityMetric, inputs.BureaucracyCapacity },
                { ClimateKeys.CleanMetric, inputs.CleanEmission },
                { ActorKeys.AllianceSecurity, inputs.AllianceSecurity },
            };
            foreach (AssetValue asset in assets)
            {
                metrics[asset.StockId] = asset.Level(country.Ledger.Get(asset.StockId), finance.Output);
            }

            return metrics;
        }

        public static Outlook Average(IReadOnlyList<Outlook> years)
        {
            var satisfaction = Mean(years, outlook => outlook.Satisfaction);
            return new Outlook(satisfaction, Mean(years, outlook => outlook.Metrics), years[years.Count - 1].Final);
        }

        internal static double NormalizeDebtRatio(double netDebt, double output, double reference, double half)
        {
            double outputScale = Math.Max(output, reference) * half;
            return netDebt / (Math.Abs(netDebt) + outputScale);
        }

        private static double LivingStandard(Country country, double raw, double half)
        {
            double resolved = Math.Max(0.0, country.Modifiers.Resolve(SocietyKeys.LivingStandard, raw));
            return resolved > 0.0 ? resolved / (resolved + half) : 0.0;
        }

        private static double DebtMetric(FinanceReading finance, MetricInputs inputs)
        {
            double reference = inputs.DebtOutputReference;
            return NormalizeDebtRatio(Math.Max(0.0, finance.NetDebt), finance.Output, reference, inputs.DebtRatioHalf);
        }

        private static double MilitaryLevel(Country country, MetricInputs inputs)
        {
            if (inputs.MilitaryStrength <= 0.0)
            {
                return 0.0;
            }

            double population = country.Ledger.Get(inputs.PopulationStockId) + country.Ledger.Get(inputs.TroopsStockId);
            double scale = population > 0.0 ? inputs.MilitaryStrength / population : 0.0;
            return scale > 0.0 ? scale / (scale + inputs.MilitaryHalf) : 0.0;
        }

        private static double ResearchLevel(MetricInputs inputs, double annualOutput)
        {
            double ratio = annualOutput > 0.0 ? inputs.ResearchKnowledge / annualOutput : 0.0;
            double knowledge = ratio > 0.0 ? ratio / (ratio + inputs.ResearchHalf) : 0.0;
            return (0.5 * inputs.ResearchProgress) + (0.5 * knowledge);
        }

        private static Dictionary<string, double> Mean(IReadOnlyList<Outlook> years, Pick select)
        {
            var mean = new Dictionary<string, double>();
            foreach (string key in select(years[0]).Keys)
            {
                double total = 0.0;
                foreach (Outlook year in years)
                {
                    total += select(year)[key];
                }

                mean[key] = total / years.Count;
            }

            return mean;
        }
    }
}
