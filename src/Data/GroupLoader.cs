using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class GroupLoader
    {
        public static List<GroupDefinition> Load(JToken section, ISet<string> needIds)
        {
            var groups = new List<GroupDefinition>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "groups"))
            {
                string id = ContentCheck.Text(item, "id", "group");
                ContentCheck.Unique(seen, id, "group");
                var weights = ContentCheck.Amounts(item, "needs", needIds, true);
                if (weights.Count == 0)
                {
                    throw new InvalidDataException("group '" + id + "' needs at least one need weight");
                }

                groups.Add(new GroupDefinition(id, weights, LoadPower(item, id), LoadAspiration(item, id)));
            }

            return groups;
        }

        private static Aspiration LoadAspiration(JToken item, string id)
        {
            string owner = "group '" + id + "'";
            double subsistence = ContentCheck.Fraction(item, "expectation", owner);
            return new Aspiration(subsistence, ContentCheck.Positive(item, "standardExpectation", owner));
        }

        private static PowerEnds LoadPower(JToken item, string id)
        {
            string owner = "group '" + id + "' power";
            JToken power = item["power"] ?? throw new InvalidDataException(owner + " is missing");
            double democratic = ContentCheck.Positive(power, "democratic", owner);
            return new PowerEnds(democratic, ContentCheck.Positive(power, "authoritarian", owner));
        }
    }
}
