using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ContentCheck
    {
        public static string Text(JToken item, string key, string owner)
        {
            string? value = item.Value<string>(key);
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidDataException(owner + " needs a non-empty '" + key + "'");
            }

            return value;
        }

        public static double Rate(JToken item, string key, string owner)
        {
            double value = item.Value<double?>(key) ?? 0.0;
            if (value < 0.0 || value > 1.0)
            {
                throw new InvalidDataException(owner + " needs '" + key + "' between 0 and 1");
            }

            return value;
        }

        public static double Fraction(JToken item, string key, string owner)
        {
            double value = Required(item, key, owner);
            if (value < 0.0 || value > 1.0)
            {
                throw new InvalidDataException(owner + " needs '" + key + "' between 0 and 1");
            }

            return value;
        }

        public static double Number(JToken item, string key, string owner)
        {
            return Required(item, key, owner);
        }

        public static double Positive(JToken item, string key, string owner)
        {
            double value = Required(item, key, owner);
            if (value <= 0.0)
            {
                throw new InvalidDataException(owner + " needs a positive '" + key + "'");
            }

            return value;
        }

        public static int Count(JToken item, string key, string owner)
        {
            return (int)Math.Ceiling(Positive(item, key, owner));
        }

        public static IEnumerable<JToken> Items(JToken item, string key)
        {
            JToken? section = item[key];
            if (section == null)
            {
                return new List<JToken>();
            }

            return section.Children().ToList();
        }

        public static void Known(ISet<string> known, string reference, string owner)
        {
            if (!known.Contains(reference))
            {
                throw new InvalidDataException(owner + " references unknown id '" + reference + "'");
            }
        }

        public static void Unique(ISet<string> seen, string id, string kind)
        {
            if (!seen.Add(id))
            {
                throw new InvalidDataException("duplicate " + kind + " id '" + id + "'");
            }
        }

        public static Dictionary<string, double> Amounts(JToken item, string key, ISet<string> known, bool isPositive)
        {
            var amounts = new Dictionary<string, double>();
            string owner = "'" + item.Value<string>("id") + "' " + key;
            JToken? section = item[key];
            if (section == null)
            {
                return amounts;
            }

            foreach (JProperty property in section.Children<JProperty>())
            {
                Known(known, property.Name, owner);
                double amount = property.Value.Value<double>();
                if (amount < 0.0 || (isPositive && amount <= 0.0))
                {
                    throw new InvalidDataException(owner + " has invalid amount for '" + property.Name + "'");
                }

                amounts[property.Name] = amount;
            }

            return amounts;
        }

        private static double Required(JToken item, string key, string owner)
        {
            return item.Value<double?>(key) ?? throw new InvalidDataException(owner + " needs a number '" + key + "'");
        }
    }
}
