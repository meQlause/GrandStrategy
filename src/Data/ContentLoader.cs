using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Countries = System.Collections.Generic.IReadOnlyList<GS.Core.Country>;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;
using Recipes = System.Collections.Generic.IReadOnlyList<GS.Core.Recipe>;
using References = GS.Data.FinanceReferences;
using Stocks = System.Collections.Generic.IReadOnlyList<GS.Data.StockDefinition>;

namespace GS.Data
{
    public static class ContentLoader
    {
        public static ContentSet Load(string directory)
        {
            IdentityRules identity = IdentityLoader.Load(ContentFiles.ReadOptional(directory, ContentFiles.Identity));
            List<StockDefinition> stocks = StockLoader.Load(ContentFiles.Read(directory, ContentFiles.Stocks));
            var stockIds = new HashSet<string>(stocks.Select(stock => stock.StockId));
            List<Recipe> recipes = RecipeLoader.Load(ContentFiles.Read(directory, ContentFiles.Recipes), stockIds);
            return BuildContent(directory, stocks, recipes, identity);
        }

        private static ContentSet BuildContent(string directory, Stocks stocks, Recipes recipes, IdentityRules identity)
        {
            var stockIds = new HashSet<string>(stocks.Select(stock => stock.StockId));
            var recipeIds = new HashSet<string>(recipes.Select(recipe => recipe.RecipeId));
            JToken countryRoot = ContentFiles.Read(directory, ContentFiles.Countries);
            List<Country> countries = CountryLoader.Load(countryRoot, stockIds, recipeIds);
            ProvinceCheck.Validate(countries);
            JToken worldRoot = ContentFiles.Read(directory, ContentFiles.World);
            WeatherSetting weather = LoadWeather(worldRoot, recipeIds);
            PopulationRules population = LoadPopulation(directory, worldRoot, stockIds).WithIdentity(identity);
            var scaling = ScalingLoader.Load(worldRoot, stockIds);
            SocietySetup society = SocietyLoader.Load(worldRoot, countryRoot, recipeIds, population);
            JToken financeRoot = ContentFiles.Read(directory, ContentFiles.Finance);
            TradeRules trade = LoadTrade(directory, stockIds, countries);
            var references = new FinanceReferences(stockIds, recipeIds, countries, trade.Tradable);
            FinanceRules rules = FinanceLoader.Load(financeRoot, references);
            ActorRules actors = LoadActors(directory, references, rules);
            var ranges = actors.Policy.Levers.ToDictionary(lever => lever.Target, lever => lever.Range);
            ProgramLoader.CheckLevers(rules.Programs, ranges);
            MigrationLoader.Check(population.Migration, ranges.GetValueOrDefault(MigrationKeys.Immigration));
            WarRules war = LoadWar(directory, references, ranges, countries).WithIdentity(identity);
            ClimateRules climate = LoadClimate(directory, recipeIds, ranges);
            AiRules aiRules = LoadAiRules(directory, references, ranges);
            FinanceRules financeRules = rules.WithBureaucracy(actors.Bureaucracy).WithClimate(climate);
            var finance = LoadFinance(financeRoot, references, financeRules.WithAiRules(aiRules), ranges);
            var economy = new EconomyRules(scaling, finance, trade);
            var world = new WorldRules(weather, population, economy, new PoliticsSetup(society, actors, war));
            var content = new ContentSet(stocks, recipes, countries, world) { Identity = identity };
            content.Climate = climate;
            content.AiRules = aiRules;
            return LoadOptional(content, directory, references, ranges);
        }

        private static TradeRules LoadTrade(string directory, ISet<string> stockIds, Countries countries)
        {
            var countryIds = new HashSet<string>(countries.Select(country => country.CountryId));
            JToken? trade = ContentFiles.ReadOptional(directory, ContentFiles.Trade);
            JToken? starts = ContentFiles.ReadOptional(directory, ContentFiles.Relations);
            return TradeLoader.Load(trade, starts, stockIds, countryIds);
        }

        private static AiRules LoadAiRules(string directory, References references, Ranges ranges)
        {
            JToken? aiRoot = ContentFiles.ReadOptional(directory, ContentFiles.AiConfig);
            return AiLoader.Load(aiRoot, references, ranges);
        }

        private static ClimateRules LoadClimate(string directory, ISet<string> recipeIds, Ranges ranges)
        {
            JToken? climateRoot = ContentFiles.ReadOptional(directory, ContentFiles.Climate);
            return ClimateLoader.Load(climateRoot, recipeIds, ranges);
        }

        private static FinanceSetup LoadFinance(JToken root, References references, FinanceRules rules, Ranges ranges)
        {
            var basis = new PolicyBasis(rules.Spending, ranges);
            return new FinanceSetup(rules, PolicyLoader.Load(root, references, basis));
        }

        private static ActorRules LoadActors(string directory, FinanceReferences references, FinanceRules rules)
        {
            JToken actorRoot = ContentFiles.Read(directory, ContentFiles.Actors);
            var budgets = rules.Spending.Categories.Select(item => FiscalPolicy.BudgetPrefix + item.CategoryId);
            var programs = rules.Programs.Packages.Select(item => item.Target);
            return ActorLoader.Load(actorRoot, references, budgets.Concat(programs));
        }

        private static void ValidateSeaZones(IReadOnlyList<Country> countries, IReadOnlyCollection<string> zones)
        {
            var known = new HashSet<string>(zones);
            foreach (Country country in countries)
            {
                foreach (Province province in country.Provinces)
                {
                    foreach (string zone in province.Traits.SeaZones)
                    {
                        ContentCheck.Known(known, zone, "province " + province.ProvinceId + " sea zone");
                    }
                }
            }
        }

        private static ContentSet LoadOptional(ContentSet content, string path, References refs, Ranges ranges)
        {
            content.Research = ResearchLoader.Load(path, refs.StockIds);
            CheckResearch(content, ranges);
            JToken? focus = ContentFiles.ReadOptional(path, ContentFiles.ProvinceFocus);
            content.ProvinceFocus = ProvinceFocusLoader.Load(focus, content, refs);
            content.Dollars = DollarLoader.Load(ContentFiles.ReadOptional(path, ContentFiles.Dollars), refs.CountryIds);
            content.Growth = GrowthLoader.Load(ContentFiles.ReadOptional(path, ContentFiles.Growth), refs.CountryIds);
            content.ProvinceLand = ProvinceLandLoader.Load(ContentFiles.ReadOptional(path, ContentFiles.ProvinceLand));
            content.Collapse = CollapseLoader.Load(ContentFiles.ReadOptional(path, ContentFiles.Collapse));
            JToken? rankings = ContentFiles.ReadOptional(path, ContentFiles.Rankings);
            content.Rankings = RankingLoader.Load(rankings, refs.StockIds);
            JToken? diplomacy = ContentFiles.ReadOptional(path, ContentFiles.Diplomacy);
            content.Diplomacy = DiplomacyLoader.Load(diplomacy);
            if (content.Diplomacy.Espionage.IsActive)
            {
                ContentCheck.Known(refs.StockIds, content.Diplomacy.Espionage.ReputationStockId, "espionage");
                foreach (string stockId in content.Diplomacy.Espionage.SabotageTargets)
                {
                    ContentCheck.Known(refs.StockIds, stockId, "espionage sabotageTargets");
                }
            }

            return content;
        }

        private static void CheckResearch(ContentSet content, Ranges ranges)
        {
            if (content.Research == null)
            {
                return;
            }

            var branchIds = new HashSet<string>(content.Research.Branches.Select(branch => branch.BranchId));
            CheckBranch(branchIds, content.World.Politics.War.Combat.Field.Missiles.BranchId, "missiles");
            CheckBranch(branchIds, content.World.Politics.War.Combat.Field.Nuclear.Delivery.BranchId, "nuclear");
            CheckBranch(branchIds, content.Climate.CleanTechBranch, "climate");
            CheckBranch(branchIds, content.AiRules.Stocks.BranchId, "ai");
            CheckBranch(branchIds, content.Diplomacy.Espionage.AiBranchId, "espionage");
            foreach (EthicsTrigger trigger in content.Identity.EthicsTriggers)
            {
                CheckBranch(branchIds, trigger.BranchId, "identity ethics");
            }

            int levels = content.Research.Tuning.Levels.Count;
            if (ranges.TryGetValue(ResearchKeys.Budget, out LeverRange? range) && range.Levels.Count != levels)
            {
                throw new InvalidDataException("research budget lever needs one level per research budget level");
            }
        }

        private static void CheckBranch(ISet<string> branchIds, string branchId, string owner)
        {
            if (!string.IsNullOrEmpty(branchId))
            {
                ContentCheck.Known(branchIds, branchId, owner);
            }
        }

        private static WarRules LoadWar(string directory, References references, Ranges ranges, Countries countries)
        {
            JToken? root = ContentFiles.ReadOptional(directory, ContentFiles.War);
            WarRules war = WarLoader.Load(root, references.StockIds, references.RecipeIds);
            LeverRange? quality = ranges.GetValueOrDefault(MilitaryKeys.Quality);
            WarLoader.Check(war, quality, ranges.GetValueOrDefault(MilitaryKeys.Mobilization));
            ValidateSeaZones(countries, war.Combat.Field.Naval.Zones);
            return war;
        }

        private static PopulationRules LoadPopulation(string directory, JToken worldRoot, ISet<string> stockIds)
        {
            JToken? migrationRoot = ContentFiles.ReadOptional(directory, ContentFiles.Migration);
            MigrationRules migration = MigrationLoader.Load(migrationRoot, stockIds);
            return PopulationLoader.Load(worldRoot, stockIds).WithMigration(migration);
        }

        private static WeatherSetting LoadWeather(JToken root, ISet<string> recipeIds)
        {
            JToken section =
                root["harvestWeather"] ?? throw new InvalidDataException("world.json needs 'harvestWeather'");
            string recipeId = ContentCheck.Text(section, "recipe", "harvestWeather");
            ContentCheck.Known(recipeIds, recipeId, "harvestWeather");
            double minimum = section.Value<double>("min");
            double maximum = section.Value<double>("max");
            if (minimum <= 0.0 || maximum < minimum)
            {
                throw new InvalidDataException("harvestWeather needs 0 < min <= max");
            }

            return new WeatherSetting(recipeId, minimum, maximum);
        }
    }
}
