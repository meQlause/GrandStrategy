using System;
using System.Collections.Generic;
using GS.Core;
using GS.Society;

namespace GS.Sim
{
    internal static class TechNeeds
    {
        public static IReadOnlyDictionary<string, double> Read(Country country, ModelSet models)
        {
            string id = country.CountryId;
            SocietyReading society = models.Society.Read(id);
            bool isAtWar = models.War.Book.IsAtWar(id);
            NuclearRules nuclear = models.Content.World.Politics.War.Combat.Field.Nuclear;
            double wealth = models.Growth.Wealth(id, models);
            return new Dictionary<string, double>
            {
                { "pangan", Shortage(society, "pangan") },
                { "energi", Shortage(society, "energi") },
                { "kesehatan", Shortage(society, "kesehatan") },
                { "pendidikan", Shortage(society, "pendidikan") },
                { "kesejahteraan", 1.0 - Math.Min(1.0, society.Stability + 0.2) },
                { "gejolak", 1.0 - society.Stability },
                { "korupsi", society.Corruption },
                { "iklim", models.Climate.Exposure(country, models) },
                { "ancaman", Math.Min(1.0, models.Trade.Relations.Hostility(id)) },
                { "perang", isAtWar ? 1.0 : 0.0 },
                { "pantai", ClimateImpact.CoastalShare(models.War.Map, id) },
                { "nuklir", nuclear.IsActive && country.Ledger.Get(nuclear.Delivery.StockId) > 0.0 ? 1.0 : 0.0 },
                { "kaya", wealth },
                { "pabrik", 1.0 - wealth },
            };
        }

        private static double Shortage(SocietyReading society, string stockId) =>
            society.Levels.TryGetValue(stockId, out double level) ? 1.0 - Math.Clamp(level, 0.0, 1.0) : 0.5;
    }
}
