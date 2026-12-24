using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GS.Shapes
{
    internal static class FormulaToken
    {
        public static Formula Read(JToken source)
        {
            return source.Type == JTokenType.String
                ? FormulaReader.Read(source.ToString())
                : new Formula((float)source);
        }

        public static Formula Read(JToken? source, float fallback)
        {
            return source != null ? Read(source) : new Formula(fallback);
        }

        public static Formula[] Row(JToken? source, float fallback)
        {
            if (source is JArray row)
            {
                return row.Select(item => Read(item)).ToArray();
            }

            Formula single = Read(source, fallback);
            return new[] { single, single, single };
        }

        public static IReadOnlyList<Formula[]> Rows(JToken? source)
        {
            return source is JArray rows ? rows.Select(row => Row(row, 0f)).ToList() : new List<Formula[]>();
        }
    }
}
