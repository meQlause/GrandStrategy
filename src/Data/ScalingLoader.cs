using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ScalingLoader
    {
        public static CapacityScaling Load(JToken root, ISet<string> stockIds)
        {
            JToken section =
                root["capitalScaling"] ?? throw new InvalidDataException("world.json needs 'capitalScaling'");
            string stockId = ContentCheck.Text(section, "stock", "capitalScaling");
            ContentCheck.Known(stockIds, stockId, "capitalScaling");
            var natural = (section["natural"] ?? new JArray()).Select(item => item.Value<string>() ?? string.Empty);
            double elasticity = ContentCheck.Fraction(section, "elasticity", "capitalScaling");
            return new CapacityScaling(stockId, elasticity, natural.ToList());
        }
    }
}
