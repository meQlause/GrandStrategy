using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class RelationLoader
    {
        public static RelationRules Load(JToken? section, JToken? starts, ISet<string> countryIds)
        {
            if (section == null)
            {
                return RelationRules.None;
            }

            RelationImpacts amounts = Impacts(section);
            RelationTuning tuning = Tuning(section);
            JToken fallback = section["default"] ?? throw new InvalidDataException("relations needs 'default'");
            var table = new RelationStarts(Pairs(section, starts, countryIds), Start(fallback));
            return new RelationRules(amounts, tuning, Bands(section), table);
        }

        private static RelationImpacts Impacts(JToken section)
        {
            JToken item = section["impacts"] ?? throw new InvalidDataException("relations needs 'impacts'");
            double sanction = ContentCheck.Number(item, "sanction", "relations impacts");
            double ban = ContentCheck.Number(item, "ban", "relations impacts");
            double tariff = ContentCheck.Number(item, "tariff", "relations impacts");
            return new RelationImpacts(sanction, ban, tariff, ContentCheck.Number(item, "trade", "relations impacts"));
        }

        private static RelationTuning Tuning(JToken section)
        {
            double drift = ContentCheck.Rate(section, "driftRate", "relations");
            double cost = ContentCheck.Number(section, "costScale", "relations");
            double tariff = ContentCheck.Fraction(section, "highTariff", "relations");
            return new RelationTuning(drift, cost, tariff, ContentCheck.Fraction(section, "grudge", "relations"));
        }

        private static List<StabilityBand> Bands(JToken section)
        {
            var bands = new List<StabilityBand>();
            foreach (JToken item in ContentCheck.Items(section, "bands"))
            {
                string name = ContentCheck.Text(item, "name", "relation band");
                bands.Add(new StabilityBand(name, ContentCheck.Number(item, "min", "relation band '" + name + "'")));
            }

            bool isAscending = bands.Zip(bands.Skip(1), (low, high) => low.Minimum < high.Minimum).All(ok => ok);
            if (bands.Count == 0 || bands[0].Minimum > -1.0 || !isAscending)
            {
                throw new InvalidDataException("relation bands must start at -1 and ascend");
            }

            return bands;
        }

        private static Dictionary<string, RelationStart> Pairs(JToken section, JToken? starts, ISet<string> countryIds)
        {
            var pairs = new Dictionary<string, RelationStart>();
            AddSymmetric(pairs, starts, countryIds);
            foreach (JProperty property in (section["pairs"] ?? new JObject()).Children<JProperty>())
            {
                string[] names = property.Name.Split('>');
                bool isKnown = names.Length == 2 && names.All(countryIds.Contains) && names[0] != names[1];
                if (!isKnown)
                {
                    throw new InvalidDataException("relation pair '" + property.Name + "' needs two known countries");
                }

                pairs[property.Name] = Start(property.Value);
            }

            return pairs;
        }

        private static void AddSymmetric(Dictionary<string, RelationStart> pairs, JToken? starts, ISet<string> ids)
        {
            foreach (JProperty holder in (starts?["pairs"] ?? new JObject()).Children<JProperty>())
            {
                foreach (JProperty target in holder.Value.Children<JProperty>())
                {
                    bool isKnown = ids.Contains(holder.Name) && ids.Contains(target.Name);
                    double value = target.Value.Value<double>();
                    if (!isKnown || holder.Name == target.Name || Math.Abs(value) > 1.0)
                    {
                        string pair = holder.Name + ">" + target.Name;
                        throw new InvalidDataException("start relation '" + pair + "' is invalid");
                    }

                    var start = new RelationStart(value, value);
                    pairs[holder.Name + ">" + target.Name] = start;
                    pairs[target.Name + ">" + holder.Name] = start;
                }
            }
        }

        private static RelationStart Start(JToken item)
        {
            double initial = ContentCheck.Number(item, "initial", "relation start");
            double baseline = ContentCheck.Number(item, "baseline", "relation start");
            if (Math.Abs(initial) > 1.0 || Math.Abs(baseline) > 1.0)
            {
                throw new InvalidDataException("relation values lie between -1 and 1");
            }

            return new RelationStart(initial, baseline);
        }
    }
}
