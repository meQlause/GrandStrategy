using System;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;

namespace GS.Data
{
    internal static class LevelChoice
    {
        public static int Pick(JToken? group, string key, Ranges ranges, string target)
        {
            LeverRange range = ranges.TryGetValue(target, out LeverRange? found)
                ? found
                : throw new InvalidDataException("no policy lever for '" + target + "'");
            string? name = group?.Value<string>(key);
            if (name == null)
            {
                return 0;
            }

            try
            {
                return range.StepOf(name);
            }
            catch (ArgumentException)
            {
                throw new InvalidDataException("'" + target + "' has no level named '" + name + "'");
            }
        }
    }
}
