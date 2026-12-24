using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GS.Shapes
{
    public sealed class LogoBook
    {
        private const float UsualYaw = -40f;
        private const float UsualPitch = 30f;
        private const int SeedRange = 9973;
        private const uint CheckPolynomial = 0xEDB88320u;

        private readonly Dictionary<string, LogoLook> _looks = new Dictionary<string, LogoLook>();

        public IReadOnlyCollection<string> Names => _looks.Keys;

        public void Add(string branchId, string json)
        {
            JObject source = JObject.Parse(json);
            Keep(branchId, source["branch"]);
            foreach (JProperty lane in Items(source, "lanes"))
            {
                Keep(branchId + "." + lane.Name, lane.Value);
            }

            foreach (JProperty look in Items(source, "looks"))
            {
                Keep(look.Name, look.Value);
            }
        }

        public LogoLook? Find(string id) => _looks.TryGetValue(id, out LogoLook? look) ? look : null;

        private static IEnumerable<JProperty> Items(JObject source, string key) =>
            source[key] is JObject table ? table.Properties() : Enumerable.Empty<JProperty>();

        private static int SeedOf(string text)
        {
            uint check = uint.MaxValue;
            foreach (char letter in text)
            {
                check ^= letter;
                for (int bit = 0; bit < 8; bit++)
                {
                    check = (check >> 1) ^ ((check & 1) * CheckPolynomial);
                }
            }

            return (int)(~check % SeedRange);
        }

        private void Keep(string id, JToken? source)
        {
            if (!(source is JObject table))
            {
                return;
            }

            string shape =
                table["shape"]?.ToString() ?? throw new InvalidDataException("logo '" + id + "' has no shape");
            Dictionary<string, float> inputs = Items(table, "in")
                .ToDictionary(item => item.Name, item => (float)item.Value);
            _looks[id] = new LogoLook(shape, inputs, (int?)table["seed"] ?? SeedOf(id))
            {
                Yaw = (float?)table["yaw"] ?? UsualYaw,
                Pitch = (float?)table["pitch"] ?? UsualPitch,
                Squash = (float?)table["squash"] ?? 1f,
            };
        }
    }
}
