using System;
using GS.Core;

namespace GS.War
{
    public static class ForceRule
    {
        public static double Strength(StockLedger ledger, WarRules rules, QualityLevel quality, double supplyFactor)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            ForceRules force = (rules ?? throw new ArgumentNullException(nameof(rules))).Combat.Force;
            double troops = stocks.Get(rules.Stocks.TroopsId);
            if (troops <= 0.0)
            {
                return 0.0;
            }

            double wanted = troops * force.EquipmentPerTroop;
            double ratio = Math.Min(1.0, stocks.Get(rules.Stocks.EquipmentId) / wanted);
            double equipped = force.UnequippedPower + ((1.0 - force.UnequippedPower) * ratio);
            return troops
                * equipped
                * (quality ?? throw new ArgumentNullException(nameof(quality))).Power
                * supplyFactor;
        }

        public static double EffectiveStrength(Country country, WarRules rules, QualityLevel quality, double factor)
        {
            Country holder = country ?? throw new ArgumentNullException(nameof(country));
            double scale = holder.Modifiers.Resolve(MilitaryKeys.QualityPower, 1.0);
            return Strength(holder.Ledger, rules, quality, factor * scale * TechScale.Read(holder, TechTargets.Land));
        }

        public static void Wear(StockLedger ledger, WarRules rules, QualityLevel quality, double weeks)
        {
            StockLedger stocks = ledger ?? throw new ArgumentNullException(nameof(ledger));
            ForceRules force = (rules ?? throw new ArgumentNullException(nameof(rules))).Combat.Force;
            double troops = stocks.Get(rules.Stocks.TroopsId);
            double worn =
                troops * force.WearPerStrength * (quality ?? throw new ArgumentNullException(nameof(quality))).Wear;
            stocks.Remove(rules.Stocks.EquipmentId, worn * weeks);
        }
    }
}
