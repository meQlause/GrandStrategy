using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    internal static class CivilQualityStep
    {
        public static void Apply(Country country, ModelSet models)
        {
            CivilQualityRules rules = models.Finance.Rules.CivilQuality;
            if (!rules.IsActive)
            {
                return;
            }

            string id = country.CountryId;
            int step = models.Finance.Policy(id).Steps.GetValueOrDefault(FinanceKeys.QualityStandard, 1);
            double standard = rules.StandardAt(step);
            double volume = rules.VolumeAt(step);
            double people = Math.Max(1.0, country.Ledger.Get(models.Content.World.Population.PopulationStockId));
            double schooling = Saturate(country.Ledger.Get(rules.SchoolingStock) / people, rules.SchoolingHalf);
            double capital = Saturate(country.Ledger.Get(rules.CapitalStock) / people, rules.CapitalHalf);
            double quality = Math.Clamp((standard * 0.45) + (schooling * 0.35) + (capital * 0.2), 0.0, 1.0);
            models.Finance.SetCivilQuality(id, quality);
            country.Modifiers.RemoveSource(FinanceKeys.QualitySource);
            country.Modifiers.Put(new Modifier(FinanceKeys.QualitySource, rules.TargetRecipe, volume, 0.0));
            if (rules.LivingBonus > 0.0)
            {
                double living = Math.Max(0.85, 1.0 + ((quality - 0.5) * rules.LivingBonus));
                country.Modifiers.Put(new Modifier(FinanceKeys.QualitySource, SocietyKeys.LivingStandard, living, 0.0));
            }
        }

        private static double Saturate(double value, double half)
        {
            return value > 0.0 && half > 0.0 ? value / (value + half) : 0.0;
        }
    }
}
