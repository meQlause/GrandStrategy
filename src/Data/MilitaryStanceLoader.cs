using System.Collections.Generic;
using GS.Core;
using Newtonsoft.Json.Linq;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;

namespace GS.Data
{
    internal static class MilitaryStanceLoader
    {
        public static void Fill(Dictionary<string, int> steps, JToken item, Ranges ranges)
        {
            JToken? group = item["military"];
            Put(steps, group?["mobilization"], ranges, MilitaryKeys.Mobilization);
            Put(steps, group?["quality"], ranges, MilitaryKeys.Quality);
        }

        private static void Put(Dictionary<string, int> steps, JToken? name, Ranges ranges, string target)
        {
            if (ranges.ContainsKey(target))
            {
                var holder = new JObject { { "level", name } };
                steps[target] = LevelChoice.Pick(holder, "level", ranges, target);
            }
        }
    }
}
