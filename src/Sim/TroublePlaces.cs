using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal static class TroublePlaces
    {
        private const string Factory = "pabrik";

        public static IReadOnlyList<string> Pick(ModelSet models, string countryId, TroublePull pull, double severity)
        {
            TerritoryMap map = models.War.Map;
            IReadOnlyList<string> held = map.HeldBy(countryId);
            int count = Math.Max(1, (int)Math.Ceiling(held.Count * Math.Min(1.0, severity)));
            return held.Where(id => pull != TroublePull.Coast || map.Province(id).Traits.SeaZone != null)
                .OrderByDescending(id => Weight(models, id, pull))
                .ThenBy(id => id, StringComparer.Ordinal)
                .Take(count)
                .ToList();
        }

        private static double Weight(ModelSet models, string provinceId, TroublePull pull)
        {
            Province province = models.War.Map.Province(provinceId);
            switch (pull)
            {
                case TroublePull.Farms:
                    return Made(models, provinceId, ClimateKeys.FarmRecipe, province.ResourceShare);
                case TroublePull.Industry:
                    return Made(models, provinceId, Factory, province.PopulationShare);
                case TroublePull.Separatism:
                    return models.Focus?.Life.Separatism(provinceId) ?? province.PopulationShare;
                default:
                    return models.Focus?.Life.Share(provinceId) ?? province.PopulationShare;
            }
        }

        private static double Made(ModelSet models, string provinceId, string recipeId, double fallback) =>
            models.Focus?.Contribution(provinceId, recipeId) ?? fallback;
    }
}
