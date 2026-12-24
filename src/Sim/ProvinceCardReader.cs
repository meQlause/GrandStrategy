using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Amounts = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Sim
{
    internal static class ProvinceCardReader
    {
        public static ProvinceCard? Read(ModelSet models, string provinceId)
        {
            ProvinceProfileReading? profile = models.Focus?.Life.Integration.ReadProfile(provinceId);
            if (models.Focus == null || profile == null)
            {
                return null;
            }

            TerritoryMap map = models.War.Map;
            Province province = map.Province(provinceId);
            return new ProvinceCard(provinceId, profile)
            {
                HomeId = map.Home(provinceId),
                OwnerId = map.Owner(provinceId),
                ControllerId = map.Controller(provinceId),
                Terrain = province.Terrain,
                Latitude = province.Latitude,
                IsCoastal = province.Traits.SeaZones.Count > 0,
                FocusId = models.Focus.Read(provinceId) ?? string.Empty,
                People = People(models, models.Focus, provinceId),
                IncomePerPerson = Income(models, provinceId),
                Output = Output(models, provinceId),
                Separatism = models.Focus.Life.Separatism(provinceId),
                SeparatismAlarm = models.Focus.Rules.Life.SeparatismTrigger,
                Damage = Damage(models, provinceId),
                Production = Production(models, models.Focus, provinceId),
                CanIntegrate = IsTaken(map, provinceId) && !models.Focus.Life.Integration.IsCore(provinceId),
            };
        }

        private static bool IsTaken(TerritoryMap map, string provinceId) =>
            map.IsOccupied(provinceId) || map.Owner(provinceId) != map.Home(provinceId);

        private static double People(ModelSet models, ProvinceEconomy focus, string provinceId)
        {
            string owner = models.War.Map.Owner(provinceId);
            string population = models.Content.World.Population.PopulationStockId;
            return models.ById.TryGetValue(owner, out Country? country)
                ? country.Ledger.Get(population) * focus.Life.Share(provinceId)
                : 0.0;
        }

        private static double Income(ModelSet models, string provinceId)
        {
            string home = models.War.Map.Home(provinceId);
            return models.Content.Growth.Income.GetValueOrDefault(home) * models.Growth.Level(provinceId);
        }

        private static double Output(ModelSet models, string provinceId)
        {
            TerritoryMap map = models.War.Map;
            double start = models.Content.Dollars.StartGdp.GetValueOrDefault(map.Home(provinceId));
            return start * map.Province(provinceId).ResourceShare * models.Growth.Level(provinceId);
        }

        private static Amounts Damage(ModelSet models, string provinceId)
        {
            var kinds = models.War.Rules.Combat.Field.Damage;
            double Read(string stockId) => Math.Clamp(models.War.Damage.Read(provinceId, stockId), 0.0, 1.0);
            return kinds.ToDictionary(kind => kind.StockId, kind => Read(kind.StockId));
        }

        private static Amounts Production(ModelSet models, ProvinceEconomy focus, string provinceId)
        {
            string holder = models.War.Map.Controller(provinceId);
            if (!models.ById.TryGetValue(holder, out Country? country))
            {
                return new Amounts();
            }

            double Share(string recipe) =>
                Part(focus.Contribution(provinceId, recipe), focus.Capacity(country, recipe));
            return focus.Rules.RecipeIds.ToDictionary(recipe => recipe, Share);
        }

        private static double Part(double local, double whole) => whole > 0.0 ? local / whole : 0.0;
    }
}
