using System.Collections.Generic;
using System.IO;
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
            return new CapacityScaling(stockId, ContentCheck.Fraction(section, "elasticity", "capitalScaling"));
        }
    }
}
