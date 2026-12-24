using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GS.Shapes
{
    internal sealed class BlueprintReader
    {
        private static readonly string[] Slots =
        {
            "paint",
            "rubber",
            "steel",
            "metal",
            "glass",
            "cloth",
            "glow",
            "trim",
        };

        private readonly ShapeOpReader _shapes;

        public BlueprintReader(ShapeCatalog catalog)
        {
            _shapes = new ShapeOpReader(catalog);
        }

        public Blueprint Read(string name, JObject source)
        {
            try
            {
                return new Blueprint(Lets(source["let"]), Parts(source["parts"]));
            }
            catch (Exception error) when (error is InvalidDataException || error is InvalidCastException)
            {
                throw new InvalidDataException("shape '" + name + "': " + error.Message, error);
            }
        }

        private static List<KeyValuePair<string, Formula>> Lets(JToken? source)
        {
            return source is JObject table
                ? table
                    .Properties()
                    .Select(item => new KeyValuePair<string, Formula>(item.Name, FormulaToken.Read(item.Value)))
                    .ToList()
                : new List<KeyValuePair<string, Formula>>();
        }

        private static Formula? Slot(JToken? source)
        {
            if (source == null)
            {
                return null;
            }

            int slot = Array.IndexOf(Slots, source.ToString());
            return slot >= 0 ? new Formula(slot) : FormulaToken.Read(source);
        }

        private static PartFrame FrameOf(JObject source)
        {
            JToken? team = source["team"];
            return new PartFrame(new PartSkin(Slot(source["mat"]), team != null ? FormulaToken.Read(team) : null))
            {
                When = FormulaToken.Read(source["if"], 1f),
                Count = FormulaToken.Read(source["count"], 1f),
                Place = FormulaToken.Row(source["at"], 0f),
                Turn = FormulaToken.Row(source["turn"], 0f),
                Size = FormulaToken.Row(source["scale"], 1f),
                Lets = Lets(source["let"]),
                Detail = (int?)source["lod"] ?? 2,
                IsRow = source["count"] != null,
                IsMirrored = source["mirror"] != null,
            };
        }

        private List<PartNode> Parts(JToken? source)
        {
            return source is JArray list ? list.Select(item => PartOf((JObject)item)).ToList() : new List<PartNode>();
        }

        private PartNode PartOf(JObject source)
        {
            return new PartNode(FrameOf(source), _shapes.Read(source), Parts(source["parts"]));
        }
    }
}
