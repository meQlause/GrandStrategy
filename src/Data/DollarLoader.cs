using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class DollarLoader
    {
        private const string Section = "gdpBillionUsd2000";
        private const double Billion = 1e9;

        public static DollarRules Load(JToken? root, ISet<string> countryIds)
        {
            if (root == null)
            {
                return DollarRules.None;
            }

            JToken section = root[Section] ?? throw new InvalidDataException("dollars.json needs '" + Section + "'");
            var gdp = new Dictionary<string, double>();
            foreach (string id in countryIds)
            {
                gdp[id] = ContentCheck.Positive(section, id, Section) * Billion;
            }

            return new DollarRules(gdp);
        }
    }
}
