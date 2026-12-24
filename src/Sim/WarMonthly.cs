using System;
using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal static class WarMonthly
    {
        public static void Run(WarField field)
        {
            WarRules rules = field.Rules;
            foreach (Country country in field.Countries.Values)
            {
                if (country.Provinces.Count == 0 || field.Map.Holds(country.CountryId))
                {
                    Mobilize(field, country);
                    ApplyUpkeep(country, rules.Upkeep);
                }
                else
                {
                    FrontFight.ClearSanctions(field, country.CountryId);
                }
            }

            if (field.Map.HasMoved || field.HadOccupation)
            {
                OccupationModifiers.Apply(field.Map, field.Countries, rules.Terms.Occupation, field.Focus?.RecipeIds);
                field.HadOccupation = field.Map.HasMoved;
            }

            OccupationLevy.Collect(field.Map, field.Countries, rules.Terms.Occupation, field.Focus?.OutputIds);
            field.Damage.Month(field.Map, field.Countries, field.Focus?.RecipeIds);
            field.Winter.Apply(field.Countries.Values);
            AnnexPenalty.Monthly(field);
            PostwarStep.Monthly(field);
            SourFronts(field);
            AllySupport.ApplyMonthlyRelations(field);
        }

        private static void SourFronts(WarField field)
        {
            foreach (Front front in field.Book.Fronts)
            {
                Sour(field, front.SideB, front.SideA);
            }
        }

        private static void Mobilize(WarField field, Country country)
        {
            WarRules rules = field.Rules;
            string id = country.CountryId;
            int step = field.StepOf(id, MilitaryKeys.Mobilization);
            double healthy = RecruitShare.Eligible(field.Map, field.Damage, id, field.RecruitWeightOf);
            MobilizationRule.Adjust(country.Ledger, new RecruitPool(field.PopulationId, healthy), rules, step);
            double production = rules.Tables.MobilizationAt(step).Production;
            foreach (string recipeId in rules.Tables.Recipes)
            {
                country.Modifiers.Put(new Modifier(MilitaryKeys.MobilizationSource, recipeId, production, 0.0));
            }

            QualityLevel quality = field.Quality(id);
            country.Modifiers.Put(new Modifier(MilitaryKeys.QualitySource, MilitaryKeys.Budget, quality.Yield, 0.0));
            double power = field.QualityPowerFactor(id, quality.Name);
            country.Modifiers.Put(new Modifier(MilitaryKeys.QualityPowerSource, MilitaryKeys.QualityPower, power, 0.0));
        }

        private static void ApplyUpkeep(Country country, WarUpkeepRules upkeep)
        {
            if (!upkeep.IsActive)
            {
                return;
            }

            foreach (MilitaryUpkeepItem item in upkeep.Items)
            {
                double stock = country.Ledger.Get(item.StockId);
                if (stock <= 0.0)
                {
                    continue;
                }

                double funded = PayUpkeep(country.Ledger, upkeep, item.Rates, stock);
                double rate = item.Rates.DecayPerYear + (item.Rates.UnfundedDecay * (1.0 - funded));
                double loss = stock * Math.Min(1.0, rate / TickScheduler.MonthsPerYear);
                country.Ledger.Remove(item.StockId, loss);
            }
        }

        private static double PayUpkeep(StockLedger ledger, WarUpkeepRules upkeep, UpkeepRates rates, double stock)
        {
            double needMoney = stock * rates.MoneyPerUnit;
            double needEnergy = stock * rates.EnergyPerUnit;
            double paidMoney = needMoney > 0.0 ? ledger.Remove(upkeep.MoneyStockId, needMoney) / needMoney : 1.0;
            double paidEnergy = needEnergy > 0.0 ? ledger.Remove(upkeep.EnergyStockId, needEnergy) / needEnergy : 1.0;
            return Math.Min(paidMoney, paidEnergy);
        }

        private static void Sour(WarField field, string holderId, string targetId)
        {
            double amount = field.Rules.Terms.Relations.PerMonth;
            field.Relations.Nudge(holderId, targetId, new RelationCause(RelationKinds.War, targetId, amount));
        }
    }
}
