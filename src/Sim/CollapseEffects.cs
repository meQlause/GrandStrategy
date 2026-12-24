using System;
using System.Linq;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal static class CollapseEffects
    {
        public const string Source = "tunggakan";
        public const string Loyalty = "kesetiaan_pasukan";

        public static void Apply(ModelSet models, Country country, ArrearsEffects effects, CapitalFight? fight)
        {
            double reach = effects.Reach(models.Arrears.Level(country.CountryId));
            if (reach <= 0.0)
            {
                country.Modifiers.RemoveSource(Source);
                return;
            }

            country.Modifiers.Put(Source, SocietyKeys.Stability, 1.0 - (effects.Stability * reach), 0.0);
            country.Modifiers.Put(Source, MilitaryKeys.QualityPower, 1.0 - (effects.Morale * reach), 0.0);
            country.Modifiers.Put(Source, Loyalty, 1.0 - (effects.Morale * reach), 0.0);
            Desert(models, country, fight, effects.Desertion * reach);
            Unsettle(models, country, effects.Separatism * reach);
        }

        private static void Desert(ModelSet models, Country country, CapitalFight? fight, double share)
        {
            WarRules rules = models.War.Rules;
            if (fight != null)
            {
                fight.Join(country, rules, share);
                return;
            }

            string troops = rules.Stocks.TroopsId;
            double left = country.Ledger.Remove(troops, country.Ledger.Get(troops) * share);
            country.Ledger.Add(models.Content.World.Population.PopulationStockId, left);
        }

        private static void Unsettle(ModelSet models, Country country, double pressure)
        {
            ProvinceLife? life = models.Focus?.Life;
            if (life == null)
            {
                return;
            }

            foreach (string id in models.War.Map.HeldBy(country.CountryId).ToList())
            {
                double level = Math.Min(1.0, pressure * (1.0 + life.Mismatch(id, country.Identity)));
                life.SeedSeparatism(new[] { id }, level);
            }
        }
    }
}
