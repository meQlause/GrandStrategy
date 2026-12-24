using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class WarLoader
    {
        public static WarRules Load(JToken? root, ISet<string> stockIds, ISet<string> recipeIds)
        {
            if (root == null)
            {
                return WarRules.None;
            }

            WarStocks stocks = LoadStocks(root, stockIds);
            OccupationRules occupation = LoadOccupation(root, stockIds);
            var terms = new WarTerms(occupation, LoadExhaustion(root, stockIds), Costs(root), Relations(root));
            var damage = DamageLoader.Load(root, stockIds, recipeIds);
            var damageKinds = new HashSet<string>(damage.Select(item => item.StockId));
            List<TheaterRule> theaters = TheaterLoader.Load(root, stockIds, damageKinds);
            NavalRules naval = NavalLoader.Load(root, stockIds);
            MissileRules missiles = MissileLoader.Load(root, stockIds, damageKinds);
            NuclearRules nuclear = NuclearLoader.Load(root, stockIds, recipeIds, damageKinds);
            var field = new BattlefieldRules(damage, theaters, naval, missiles)
                .WithNuclear(nuclear)
                .WithDrones(DroneLoader.Load(root, stockIds, damageKinds));
            var rules = new WarRules(stocks, LoadCombat(root, field), LoadTables(root, recipeIds), terms);
            return rules
                .WithAid(AidLoader.Load(root, stockIds))
                .WithAnnexation(AnnexationLoader.Load(root, stockIds))
                .WithUpkeep(UpkeepLoader.Load(root, stockIds))
                .WithProxy(ProxyLoader.Load(root, stockIds))
                .WithCivilWar(CivilWarLoader.Load(root))
                .WithSettlement(SettlementLoader.Load(root));
        }

        public static void Check(WarRules rules, LeverRange? quality, LeverRange? mobilization)
        {
            bool isAligned =
                quality != null
                && mobilization != null
                && quality.Levels.Count == rules.Tables.Quality.Count
                && mobilization.Levels.Count == rules.Tables.Mobilization.Count;
            if (rules.IsActive && !isAligned)
            {
                throw new InvalidDataException("war needs quality and mobilization levers matching its tables");
            }
        }

        private static WarStocks LoadStocks(JToken root, ISet<string> stockIds)
        {
            JToken section = root["stocks"] ?? throw new InvalidDataException("war needs 'stocks'");
            string troops = StockId(section, "troops", stockIds);
            string equipment = StockId(section, "equipment", stockIds);
            string ammo = StockId(section, "ammo", stockIds);
            return new WarStocks(troops, equipment, ammo, StockId(section, "fuel", stockIds));
        }

        private static string StockId(JToken section, string key, ISet<string> stockIds)
        {
            string id = ContentCheck.Text(section, key, "war stocks");
            ContentCheck.Known(stockIds, id, "war stocks");
            return id;
        }

        private static CombatRules LoadCombat(JToken root, BattlefieldRules field)
        {
            JToken section = root["combat"] ?? throw new InvalidDataException("war needs 'combat'");
            return new CombatRules(LoadSupply(section), LoadForce(section), LoadBattle(root, section), field);
        }

        private static SupplyRules LoadSupply(JToken combat)
        {
            JToken item = combat["supply"] ?? throw new InvalidDataException("combat needs 'supply'");
            double ammo = ContentCheck.Positive(item, "ammoPerTroop", "supply");
            double fuel = ContentCheck.Positive(item, "fuelPerTroop", "supply");
            double floor = ContentCheck.Fraction(item, "floor", "supply");
            return new SupplyRules(ammo, fuel, floor, ContentCheck.Fraction(item, "collapseBelow", "supply"));
        }

        private static ForceRules LoadForce(JToken combat)
        {
            JToken item = combat["force"] ?? throw new InvalidDataException("combat needs 'force'");
            double equipment = ContentCheck.Positive(item, "equipmentPerTroop", "force");
            double bare = ContentCheck.Fraction(item, "unequippedPower", "force");
            return new ForceRules(equipment, bare, ContentCheck.Rate(item, "wearPerTroop", "force"));
        }

        private static BattleRules LoadBattle(JToken root, JToken combat)
        {
            JToken item = combat["battle"] ?? throw new InvalidDataException("combat needs 'battle'");
            var names = (root["terrain"] ?? new JObject()).Children<JProperty>().Select(property => property.Name);
            var terrain = ContentCheck.Amounts(root, "terrain", new HashSet<string>(names), false);
            double kill = ContentCheck.Rate(item, "killRate", "battle");
            double pressure = ContentCheck.Rate(item, "pressureRate", "battle");
            return new BattleRules(kill, pressure, ContentCheck.Positive(item, "captureAt", "battle"), terrain);
        }

        private static MilitaryTables LoadTables(JToken root, ISet<string> recipeIds)
        {
            var quality = new List<QualityLevel>();
            foreach (JToken item in ContentCheck.Items(root, "quality"))
            {
                string name = ContentCheck.Text(item, "name", "quality");
                double yield = ContentCheck.Positive(item, "yield", name);
                double power = ContentCheck.Positive(item, "power", name);
                quality.Add(new QualityLevel(name, yield, power, ContentCheck.Positive(item, "wear", name)));
            }

            JToken section = root["mobilization"] ?? throw new InvalidDataException("war needs 'mobilization'");
            var levels = new List<MobilizationLevel>();
            foreach (JToken item in ContentCheck.Items(section, "levels"))
            {
                string name = ContentCheck.Text(item, "name", "mobilization");
                double share = ContentCheck.Rate(item, "troopShare", name);
                levels.Add(new MobilizationLevel(name, share, ContentCheck.Rate(item, "production", name)));
            }

            double recruit = ContentCheck.Rate(section, "recruitRate", "mobilization");
            return new MilitaryTables(quality, levels, recruit, Ids(section, "recipes", recipeIds));
        }

        private static OccupationRules LoadOccupation(JToken root, ISet<string> stockIds)
        {
            JToken section = root["occupation"] ?? throw new InvalidDataException("war needs 'occupation'");
            double efficiency = ContentCheck.Fraction(section, "efficiency", "occupation");
            double annex = ContentCheck.Fraction(section, "annexEfficiency", "occupation");
            var rates = new OccupationRates(efficiency, annex, ContentCheck.Rate(section, "levy", "occupation"));
            var levy = Ids(section, "levyStocks", stockIds);
            return new OccupationRules(rates, levy, Ids(section, "annexStocks", stockIds));
        }

        private static List<string> Ids(JToken section, string key, ISet<string> stockIds)
        {
            var ids = new List<string>();
            foreach (JToken item in ContentCheck.Items(section, key))
            {
                string id = item.Value<string>() ?? string.Empty;
                ContentCheck.Known(stockIds, id, "occupation " + key);
                ids.Add(id);
            }

            return ids;
        }

        private static ExhaustionRules LoadExhaustion(JToken root, ISet<string> stockIds)
        {
            JToken section = root["exhaustion"] ?? throw new InvalidDataException("war needs 'exhaustion'");
            string stockId = StockId(section, "stock", stockIds);
            double loss = ContentCheck.Number(section, "perLoss", "exhaustion");
            double week = ContentCheck.Number(section, "perWeek", "exhaustion");
            var rates = new ExhaustionRates(loss, week, ContentCheck.Number(section, "perOccupied", "exhaustion"));
            return new ExhaustionRules(stockId, rates, ContentCheck.Positive(section, "half", "exhaustion"));
        }

        private static WarCosts Costs(JToken root)
        {
            JToken section = root["costs"] ?? throw new InvalidDataException("war needs 'costs'");
            double declare = ContentCheck.Number(section, "declare", "costs");
            int step = (int)ContentCheck.Number(section, "declareStep", "costs");
            return new WarCosts(declare, step, ContentCheck.Number(section, "peace", "costs"));
        }

        private static WarRelations Relations(JToken root)
        {
            JToken section = root["relations"] ?? throw new InvalidDataException("war needs 'relations'");
            double declare = ContentCheck.Number(section, "declare", "war relations");
            return new WarRelations(declare, ContentCheck.Number(section, "perMonth", "war relations"));
        }
    }
}
