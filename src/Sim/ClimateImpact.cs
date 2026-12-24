using System;
using System.Linq;
using GS.Core;
using Map = GS.Core.TerritoryMap;
using Reading = GS.Sim.ClimateReading;

namespace GS.Sim
{
    internal static class ClimateImpact
    {
        private const string TropicalBand = "tropis";
        private const double MaxDamagePerYear = 0.1;
        private const double VulnerabilityWeight = 0.15;

        public static double CoastalShare(TerritoryMap map, string countryId)
        {
            double total = 0.0;
            double coastal = 0.0;
            foreach (string provinceId in map.HeldBy(countryId))
            {
                Province province = map.Province(provinceId);
                total += province.ResourceShare;
                if (province.Traits.SeaZone != null)
                {
                    coastal += province.ResourceShare;
                }
            }

            return total > 0.0 ? coastal / total : 0.0;
        }

        public static double Vulnerability(Country country, TerritoryMap map)
        {
            double total = 0.0;
            double tropical = 0.0;
            double coastal = 0.0;
            foreach (string provinceId in map.HeldBy(country.CountryId))
            {
                Province province = map.Province(provinceId);
                total += province.ResourceShare;
                tropical += province.Latitude == TropicalBand ? province.ResourceShare : 0.0;
                coastal += province.Traits.SeaZone != null ? province.ResourceShare : 0.0;
            }

            return total > 0.0 ? VulnerabilityWeight * ((tropical + coastal) / total) : 0.0;
        }

        public static double Exposure(ClimateRules rules, double temperatureDelta, double risk)
        {
            double warming = Math.Max(0.0, temperatureDelta) / rules.CarbonTax.RiskWarmingScale;
            return Math.Min(1.0, rules.CarbonTax.BaseRiskExposure + warming + risk);
        }

        public static void Apply(ClimateRules rules, ClimateReading state, Country country, ModelSet models)
        {
            (double farmFactor, double coastalFactor) = Factors(rules, state, country.CountryId, models.War.Map);
            double hurt = TechScale.Read(country, TechTargets.ClimateShield);
            farmFactor = Soften(farmFactor, hurt);
            coastalFactor = Soften(coastalFactor, hurt);
            bool coastalFarms = rules.Coastal.Targets.Contains(ClimateKeys.FarmRecipe);
            double netFarm = coastalFarms ? farmFactor * coastalFactor : farmFactor;
            country.Modifiers.Put(ClimateKeys.ClimateSource, ClimateKeys.FarmRecipe, netFarm, 0.0);
            foreach (string target in rules.Coastal.Targets)
            {
                if (target != ClimateKeys.FarmRecipe)
                {
                    country.Modifiers.Put(ClimateKeys.ClimateSource, target, coastalFactor, 0.0);
                }
            }
        }

        public static void ApplyDamage(ClimateRules rules, double seaLevelMeters, string countryId, ModelSet models)
        {
            double damageRate = Math.Min(MaxDamagePerYear, rules.Coastal.DamageRate(seaLevelMeters));
            if (damageRate <= 0.0 || !models.War.IsActive)
            {
                return;
            }

            TerritoryMap map = models.War.Map;
            foreach (string provinceId in map.HeldBy(countryId))
            {
                if (map.Province(provinceId).Traits.SeaZone != null)
                {
                    models.War.Damage.Inflict(provinceId, ClimateKeys.LandDamage, damageRate);
                }
            }
        }

        private static double Soften(double factor, double hurt) =>
            factor < 1.0 ? 1.0 - ((1.0 - factor) * hurt) : factor;

        private static (double Farm, double Coastal) Factors(ClimateRules rules, Reading state, string id, Map map)
        {
            double total = 0.0;
            double weightedFarm = 0.0;
            double coastal = 0.0;
            foreach (string provinceId in map.HeldBy(id))
            {
                Province province = map.Province(provinceId);
                total += province.ResourceShare;
                weightedFarm +=
                    province.ResourceShare * rules.FarmImpact.Factor(province.Latitude, state.TemperatureDelta);
                if (province.Traits.SeaZone != null)
                {
                    coastal += province.ResourceShare;
                }
            }

            double farm =
                total > 0.0
                    ? weightedFarm / total
                    : rules.FarmImpact.Factor(ClimateKeys.DefaultBand, state.TemperatureDelta);
            double coastRatio = total > 0.0 ? coastal / total : 0.0;
            return (farm, rules.Coastal.Factor(state.SeaLevelMeters, coastRatio));
        }
    }
}
