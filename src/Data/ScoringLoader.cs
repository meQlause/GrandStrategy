using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ScoringLoader
    {
        public static ScoringRules Load(JToken root, ForecastRules forecast)
        {
            JToken section = root["scoring"] ?? throw new InvalidDataException("actors.json needs 'scoring'");
            ISet<string> metrics = ActorLoader.Metrics(forecast);
            ScoringWeights weights = LoadWeights(section);
            Dictionary<string, double> objectives = Signed(section, "objectives", metrics);
            return new ScoringRules(weights, objectives, Signed(section, "risks", metrics), forecast);
        }

        private static Dictionary<string, double> Signed(JToken section, string key, ISet<string> metrics)
        {
            var weights = new Dictionary<string, double>();
            foreach (JProperty property in (section[key] ?? new JObject()).Children<JProperty>())
            {
                ContentCheck.Known(metrics, property.Name, "scoring " + key);
                weights[property.Name] = property.Value.Value<double>();
            }

            return weights;
        }

        private static ScoringWeights LoadWeights(JToken section)
        {
            double satisfaction = ContentCheck.Number(section, "satisfactionWeight", "scoring");
            double agenda = ContentCheck.Number(section, "agendaWeight", "scoring");
            double perUnit = ContentCheck.Number(section, "capitalWeight", "scoring");
            var capital = new CapitalPrice(perUnit, ContentCheck.Number(section, "capitalScarcity", "scoring"));
            return new ScoringWeights(satisfaction, agenda, capital, ContentCheck.Number(section, "margin", "scoring"));
        }
    }
}
