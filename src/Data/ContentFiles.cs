using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ContentFiles
    {
        public const string Stocks = "stocks.json";
        public const string Recipes = "recipes.json";
        public const string Countries = "countries.json";
        public const string World = "world.json";
        public const string Finance = "finance.json";
        public const string Actors = "actors.json";
        public const string Trade = "trade.json";
        public const string Relations = "relations.json";
        public const string Migration = "migration.json";
        public const string War = "war.json";
        public const string Research = "research.json";
        public const string Technologies = "technologies.json";
        public const string ProvinceFocus = "province-focus.json";
        public const string Rankings = "rankings.json";
        public const string Climate = "climate.json";
        public const string AiConfig = "ai.json";
        public const string Diplomacy = "diplomacy.json";
        public const string Identity = "identity.json";
        public const string Dollars = "dollars.json";
        public const string Growth = "growth.json";
        public const string ProvinceLand = "province-land.json";
        public const string Collapse = "collapse.json";

        public static JToken? ReadOptional(string directory, string name)
        {
            return File.Exists(Path.Combine(directory, name)) ? Read(directory, name) : null;
        }

        public static JToken Read(string directory, string name)
        {
            string path = Path.Combine(directory, name);
            if (!File.Exists(path))
            {
                throw new InvalidDataException("missing content file " + path);
            }

            try
            {
                return JToken.Parse(File.ReadAllText(path));
            }
            catch (JsonException error)
            {
                throw new InvalidDataException(name + ": " + error.Message, error);
            }
        }
    }
}
