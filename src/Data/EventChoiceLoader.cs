using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Events;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class EventChoiceLoader
    {
        public static EventChoice Load(JToken item, EventReferences known, EventTuning tuning, string eventOwner)
        {
            string id = ContentCheck.Text(item, "id", eventOwner + " choice");
            string owner = eventOwner + " choice '" + id + "'";
            List<EffectSpec> effects = ContentCheck
                .Items(item, "effects")
                .Select(effect => LoadEffect(effect, known, tuning, owner))
                .ToList();
            var stock = LoadStock(item, known, owner);
            FollowUp? followUp = LoadFollowUp(item, owner);
            var outcome = new EventOutcome(effects, stock, followUp).WithStockRatios(LoadRatios(item, known, owner));
            return new EventChoice(id, ContentCheck.Text(item, "name", owner), outcome);
        }

        private static EffectSpec LoadEffect(JToken effect, EventReferences known, EventTuning tuning, string owner)
        {
            string target = ContentCheck.Text(effect, "target", owner);
            ContentCheck.Known(known.Recipes, target, owner);
            string duration = ContentCheck.Text(effect, "duration", owner);
            if (!tuning.Durations.ContainsKey(duration))
            {
                throw new InvalidDataException(owner + " references unknown duration '" + duration + "'");
            }

            double multiplier = ContentCheck.Positive(effect, "multiplier", owner);
            return new EffectSpec(target, multiplier, ContentCheck.Number(effect, "addend", owner), duration);
        }

        private static Dictionary<string, double> LoadStock(JToken item, EventReferences known, string owner)
        {
            var changes = new Dictionary<string, double>();
            JToken? section = item["stock"];
            foreach (JProperty property in section?.Children<JProperty>() ?? Enumerable.Empty<JProperty>())
            {
                ContentCheck.Known(known.Stocks, property.Name, owner);
                changes[property.Name] = (double)property.Value;
            }

            return changes;
        }

        private static Dictionary<string, double> LoadRatios(JToken item, EventReferences known, string owner)
        {
            var ratios = new Dictionary<string, double>();
            JToken? section = item["stockRatios"];
            foreach (JProperty property in section?.Children<JProperty>() ?? Enumerable.Empty<JProperty>())
            {
                ContentCheck.Known(known.Stocks, property.Name, owner);
                double value = (double)property.Value;
                if (value < -1.0)
                {
                    throw new InvalidDataException(owner + " stockRatios must be >= -1");
                }

                ratios[property.Name] = value;
            }

            return ratios;
        }

        private static FollowUp? LoadFollowUp(JToken item, string owner)
        {
            JToken? section = item["followUp"];
            if (section == null)
            {
                return null;
            }

            long delay = (long)ContentCheck.Number(section, "delay", owner + " followUp");
            if (delay < 0)
            {
                throw new InvalidDataException(owner + " followUp needs delay >= 0");
            }

            return new FollowUp(ContentCheck.Text(section, "event", owner + " followUp"), delay);
        }
    }
}
