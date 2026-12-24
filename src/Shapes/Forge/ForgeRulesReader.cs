using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GS.Shapes
{
    internal static class ForgeRulesReader
    {
        private static readonly string[] Schemes = { "land", "air", "sea", "future" };

        public static ForgeRules Read(string json)
        {
            JObject source = JObject.Parse(json);
            JToken facet = Need(source, "facet");
            return new ForgeRules(Number(facet, "low"), Number(facet, "high"))
            {
                Budgets = Need(source, "budgets").Select(item => (int)item).ToList(),
                Traits = Need(source, "doctrine").Select(Trait).ToList(),
                Ages = Need(source, "ages").Select(Age).ToList(),
                Kinds = Kinds(source),
                Ladders = Table(Need(source, "ladders"), Ladder),
                Fallback = Table(Need(source, "fallback"), Numbers),
                Zones = Zones(Need(source, "zones")),
                DefaultZone = Text(source, "defaultZone"),
                Reach = new ForgeReach(Number(source, "futureFrom"), Number(source, "futureShare")),
                Paint = Paint(source),
            };
        }

        private static JToken Need(JToken source, string key) =>
            source[key] ?? throw new InvalidDataException("forge rules miss '" + key + "'");

        private static float Number(JToken source, string key) => (float)Need(source, key);

        private static string Text(JToken source, string key) => Need(source, key).ToString();

        private static IReadOnlyList<float> Numbers(JToken source) => source.Select(item => (float)item).ToList();

        private static ShapeColor[] Colors(JToken source) =>
            source.Select(item => ShapeColor.Parse(item.ToString())).ToArray();

        private static Dictionary<string, TItem> Table<TItem>(JToken source, Func<JToken, TItem> read) =>
            ((JObject)source).Properties().ToDictionary(item => item.Name, item => read(item.Value));

        private static ForgeTrait Trait(JToken source)
        {
            return new ForgeTrait
            {
                Name = Text(source, "trait"),
                Over = Text(source, "over"),
                Under = Text(source, "under"),
                Against = source["against"]?.ToString() ?? string.Empty,
                Low = Number(source, "low"),
                High = Number(source, "high"),
            };
        }

        private static ForgeLadder Ladder(JToken source)
        {
            Dictionary<string, float> known = Table(Need(source, "known"), item => (float)item);
            return new ForgeLadder(known, Need(source, "future").Select(item => item.ToString()).ToList());
        }

        private static ForgeAge Age(JToken source) =>
            new ForgeAge(Number(source, "gen"), Palette(Need(source, "military")), Palette(Need(source, "civil")));

        private static ForgePalette Palette(JToken source)
        {
            ShapeColor[] colors = Colors(Need(source, "colors"));
            IReadOnlyList<float> rough = Numbers(Need(source, "rough"));
            return new ForgePalette(colors, rough, Numbers(Need(source, "metal")))
            {
                Emit = Number(source, "emit"),
                Edge = Number(source, "edge"),
            };
        }

        private static Dictionary<string, ForgeKind> Kinds(JToken source)
        {
            Dictionary<string, ForgeKind> kinds = Table(Need(source, "units"), item => Kind(item, true));
            foreach (KeyValuePair<string, ForgeKind> item in Table(Need(source, "civil"), part => Kind(part, false)))
            {
                kinds[item.Key] = item.Value;
            }

            return kinds;
        }

        private static ForgeKind Kind(JToken source, bool isMilitary)
        {
            return new ForgeKind
            {
                Shape = Text(source, "shape"),
                Domain = Text(source, "domain"),
                Ladder = Text(source, "ladder"),
                Length = Number(source, "length"),
                IsMilitary = isMilitary,
            };
        }

        private static Dictionary<string, ForgeZone> Zones(JToken source)
        {
            var zones = new Dictionary<string, ForgeZone>();
            foreach (JToken item in source)
            {
                Dictionary<string, IReadOnlyList<ShapeColor[]>> schemes = SchemesOf(item);
                ForgePattern[] patterns = Need(item, "patterns")
                    .Select(name => Enum.Parse<ForgePattern>(name.ToString(), true))
                    .ToArray();
                var zone = new ForgeZone(schemes, patterns);
                zones[Text(item, "id")] = zone;
                foreach (JToken country in Need(item, "countries"))
                {
                    zones[country.ToString()] = zone;
                }
            }

            return zones;
        }

        private static Dictionary<string, IReadOnlyList<ShapeColor[]>> SchemesOf(JToken source)
        {
            var schemes = new Dictionary<string, IReadOnlyList<ShapeColor[]>>();
            foreach (string name in Schemes)
            {
                schemes[name] = Need(source, name).Select(Colors).ToList();
            }

            return schemes;
        }

        private static ForgePaintRules Paint(JToken source)
        {
            JToken paint = Need(source, "paint");
            return new ForgePaintRules
            {
                FadeFrom = Number(paint, "fadeFrom"),
                FadeTo = Number(paint, "fadeTo"),
                Warmth = Number(paint, "hue"),
                Tone = Number(paint, "tone"),
                FuturePattern = Number(paint, "futurePattern"),
                Future = Table(Need(paint, "future"), item => (float)item),
                Sizes = Table(Need(paint, "scale"), item => (float)item),
                Deep = Colors(Need(source, "deep")),
            };
        }
    }
}
