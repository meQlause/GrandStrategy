using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class NavalLoader
    {
        public static NavalRules Load(JToken root, ISet<string> stockIds)
        {
            JToken? section = root["naval"];
            if (section == null)
            {
                return NavalRules.None;
            }

            double accessLoss = ContentCheck.Fraction(section, "maxAccessLoss", "naval");
            var blockade = new BlockadeRules(accessLoss, Exposure(section));
            return new NavalRules(Zones(section), blockade, Fleet(section, stockIds), Amphibious(section));
        }

        private static FleetRules Fleet(JToken section, ISet<string> stockIds)
        {
            string stockId = ContentCheck.Text(section, "fleetStock", "naval");
            ContentCheck.Known(stockIds, stockId, "naval");
            return new FleetRules(stockId, ContentCheck.Positive(section, "fuelPerFleet", "naval"));
        }

        private static AmphibiousRules Amphibious(JToken section)
        {
            JToken item = section["amphibious"] ?? throw new InvalidDataException("naval needs 'amphibious'");
            double minSuperiority = ContentCheck.Fraction(item, "minSuperiority", "amphibious");
            double attackPenalty = ContentCheck.Fraction(item, "attackPenalty", "amphibious");
            double shoreDefence = NonNegative(item, "shoreDefence", "amphibious");
            double fleetWear = ContentCheck.Fraction(item, "fleetWear", "amphibious");
            var costs = new AmphibiousCosts(fleetWear, NonNegative(item, "fuelCost", "amphibious"));
            return new AmphibiousRules(minSuperiority, attackPenalty, shoreDefence, costs);
        }

        private static double NonNegative(JToken item, string key, string owner)
        {
            double value = ContentCheck.Number(item, key, owner);
            if (value < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }

        private static List<string> Zones(JToken section)
        {
            var zones = new List<string>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "zones"))
            {
                string id = item.Value<string>() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new InvalidDataException("naval zones need non-empty ids");
                }

                ContentCheck.Unique(seen, id, "sea zone");
                zones.Add(id);
            }

            return zones;
        }

        private static Dictionary<string, double> Exposure(JToken section)
        {
            var exposure = new Dictionary<string, double>();
            IEnumerable<JProperty> values =
                section["focusExposure"]?.Children<JProperty>() ?? Enumerable.Empty<JProperty>();
            foreach (JProperty property in values)
            {
                double value = property.Value.Value<double>();
                if (value < 0.0 || value > 1.0)
                {
                    throw new InvalidDataException("naval focus exposure must be between 0 and 1");
                }

                exposure.Add(property.Name, value);
            }

            return exposure;
        }
    }
}
