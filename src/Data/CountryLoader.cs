using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class CountryLoader
    {
        public static List<Country> Load(JToken root, ISet<string> stockIds, ISet<string> recipeIds)
        {
            var countries = new List<Country>();
            var seen = new HashSet<string>();
            foreach (JToken item in root.Children())
            {
                string id = ContentCheck.Text(item, "id", "country");
                ContentCheck.Unique(seen, id, "country");
                var ledger = new StockLedger();
                foreach (KeyValuePair<string, double> stock in ContentCheck.Amounts(item, "stocks", stockIds, false))
                {
                    ledger.Add(stock.Key, stock.Value);
                }

                var capacities = ContentCheck.Amounts(item, "capacity", recipeIds, true);
                var country = new Country(id, ledger, capacities, LoadProvinces(item, id));
                AgeStructure? age = LoadAge(item, id);
                if (age != null)
                {
                    country.SetAge(age);
                }

                countries.Add(country);
            }

            return countries;
        }

        private static AgeStructure? LoadAge(JToken item, string countryId)
        {
            JToken? section = item["ageStructure"];
            if (section == null)
            {
                return null;
            }

            string owner = "country '" + countryId + "' ageStructure";
            double young = ContentCheck.Fraction(section, "young", owner);
            double working = ContentCheck.Fraction(section, "working", owner);
            double elderly = ContentCheck.Fraction(section, "elderly", owner);
            if (young + working + elderly <= 0.0)
            {
                throw new InvalidDataException(owner + " must have positive total share");
            }

            return new AgeStructure(young, working, elderly);
        }

        private static List<Province> LoadProvinces(JToken item, string countryId)
        {
            var provinces = new List<Province>();
            var items = ContentCheck.Items(item, "provinces").ToList();
            foreach (JToken province in items)
            {
                string id = ContentCheck.Text(province, "id", "province of '" + countryId + "'");
                var neighbours = new List<string>();
                foreach (JToken neighbour in ContentCheck.Items(province, "neighbours"))
                {
                    neighbours.Add(neighbour.Value<string>() ?? string.Empty);
                }

                provinces.Add(new Province(id, neighbours, Traits(province, items.Count, id)));
            }

            return provinces;
        }

        private static ProvinceTraits Traits(JToken province, int count, string id)
        {
            string owner = "province '" + id + "'";
            double even = 1.0 / count;
            double people = province.Value<double?>("populationShare") ?? even;
            double resources = province.Value<double?>("resourceShare") ?? even;
            if (people < 0.0 || resources < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative shares");
            }

            string terrain = province.Value<string>("terrain") ?? "dataran";
            var traits = new ProvinceTraits(terrain, people, resources, province.Value<string>("seaZone"));
            JToken? zones = province["seaZones"];
            ProvinceTraits placed = zones == null ? traits : traits.WithSeaZones(zones.Values<string>().ToList()!);
            ProvinceTraits withIdentity = placed.WithIdentity(LoadIdentity(province, owner));
            return withIdentity.WithLatitude(province.Value<string>("latitude"));
        }

        private static IdentityProfile LoadIdentity(JToken province, string owner)
        {
            JToken? identity = province["identity"];
            return identity == null
                ? IdentityProfile.Empty
                : new IdentityProfile(Shares(identity, "ethnicity", owner), Shares(identity, "religion", owner), null);
        }

        private static Dictionary<string, double> Shares(JToken identity, string key, string owner)
        {
            JToken? section = identity[key];
            if (section == null)
            {
                return new Dictionary<string, double>();
            }

            var values = new Dictionary<string, double>();
            foreach (JProperty item in section.Children<JProperty>())
            {
                double value = item.Value.Value<double>();
                if (value < 0.0)
                {
                    throw new InvalidDataException(owner + " identity " + key + " shares cannot be negative");
                }

                values.Add(item.Name, value);
            }

            double total = values.Values.Sum();
            if (total > 1.000001)
            {
                throw new InvalidDataException(owner + " identity " + key + " shares must sum to at most one");
            }

            return values;
        }
    }
}
