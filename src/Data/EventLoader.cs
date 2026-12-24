using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Events;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    public static class EventLoader
    {
        private const string FileName = "events.json";
        private const int MinChoices = 2;
        private const int MaxChoices = 3;

        public static EventCatalog Load(string directory, ContentSet content)
        {
            _ = content ?? throw new ArgumentNullException(nameof(content));
            JToken root = ContentFiles.Read(directory, FileName);
            Dictionary<string, StockLevel> levels = EventLevelLoader.Load(root, StockIds(content));
            EventReferences known = References(root, content, levels.Keys);
            EventTuning tuning = LoadTuning(root, levels);
            List<EventDefinition> loaded = ContentCheck
                .Items(root, "events")
                .Select(item => LoadEvent(item, tuning, known))
                .ToList();
            CheckFollowUps(loaded);
            return new EventCatalog(tuning, loaded);
        }

        private static HashSet<string> StockIds(ContentSet content)
        {
            return new HashSet<string>(content.Stocks.Select(stock => stock.StockId));
        }

        private static EventReferences References(JToken root, ContentSet content, IEnumerable<string> levelMetrics)
        {
            var recipes = new HashSet<string>(content.Recipes.Select(recipe => recipe.RecipeId))
            {
                MilitaryKeys.Reconstruction,
            };
            return new EventReferences(StockIds(content), recipes, EventLevelLoader.Metrics(root, levelMetrics));
        }

        private static EventTuning LoadTuning(JToken root, Dictionary<string, StockLevel> levels)
        {
            int maxPending = ContentCheck.Count(root, "maxPending", FileName);
            var durations = ContentCheck.Items(root, "durations").Select(LoadDuration).ToList();
            if (durations.Count == 0 || durations.Select(item => item.DurationId).Distinct().Count() != durations.Count)
            {
                throw new InvalidDataException("events needs unique 'durations'");
            }

            int horizon = ContentCheck.Count(root, "horizonYears", FileName);
            return new EventTuning(durations.ToDictionary(item => item.DurationId), maxPending, levels, horizon);
        }

        private static DurationClass LoadDuration(JToken item)
        {
            string id = ContentCheck.Text(item, "id", "event duration");
            string owner = "event duration '" + id + "'";
            DurationShape shape = ParseEnum<DurationShape>(ContentCheck.Text(item, "shape", owner), owner);
            long ticks = (long)ContentCheck.Number(item, "ticks", owner);
            if (ticks < 0 || (shape != DurationShape.Permanent && ticks == 0))
            {
                throw new InvalidDataException(owner + " needs ticks > 0 unless permanent");
            }

            return new DurationClass(id, shape, ticks);
        }

        private static EventDefinition LoadEvent(JToken item, EventTuning tuning, EventReferences known)
        {
            string id = ContentCheck.Text(item, "id", "event");
            string owner = "event '" + id + "'";
            EventScope scope = ParseEnum<EventScope>(ContentCheck.Text(item, "scope", owner), owner);
            var header = new EventHeader(id, ContentCheck.Text(item, "family", owner), scope);
            List<EventChoice> loaded = ContentCheck
                .Items(item, "choices")
                .Select(choice => EventChoiceLoader.Load(choice, known, tuning, owner))
                .ToList();
            if (loaded.Count < MinChoices || loaded.Count > MaxChoices)
            {
                throw new InvalidDataException(owner + " needs 2 or 3 choices");
            }

            RequireUnique(loaded, owner);
            return new EventDefinition(header, LoadTrigger(item, known, owner), loaded, LoadProcedural(item, owner));
        }

        private static EventTrigger LoadTrigger(JToken item, EventReferences known, string owner)
        {
            var conditions = ContentCheck
                .Items(item, "when")
                .Select(entry => LoadCondition(entry, known, owner))
                .ToList();
            if (conditions.Count == 0)
            {
                throw new InvalidDataException(owner + " needs at least one 'when' condition");
            }

            double weight = ContentCheck.Fraction(item, "weight", owner);
            return new EventTrigger(conditions, weight, (long)ContentCheck.Number(item, "cooldown", owner));
        }

        private static EventCondition LoadCondition(JToken entry, EventReferences known, string owner)
        {
            string metric = ContentCheck.Text(entry, "metric", owner);
            ContentCheck.Known(known.Metrics, metric, owner);
            string operation = ContentCheck.Text(entry, "op", owner);
            if (operation != "above" && operation != "below")
            {
                throw new InvalidDataException(owner + " condition operation must be 'above' or 'below'");
            }

            bool isAbove = operation == "above";
            double value = ContentCheck.Number(entry, "value", owner);
            double worst = entry["worst"] == null ? value : ContentCheck.Number(entry, "worst", owner);
            if (isAbove ? worst < value : worst > value)
            {
                throw new InvalidDataException(owner + " condition 'worst' must lie beyond its 'value'");
            }

            return new EventCondition(metric, isAbove, value, worst);
        }

        private static ProceduralSpec? LoadProcedural(JToken item, string owner)
        {
            JToken? section = item["procedural"];
            if (section == null)
            {
                return null;
            }

            var names = ContentCheck.Items(section, "names").Select(name => name.ToString()).ToList();
            double min = ContentCheck.Positive(section, "min", owner + " procedural");
            double max = ContentCheck.Number(section, "max", owner + " procedural");
            if (names.Count == 0 || max < min)
            {
                throw new InvalidDataException(owner + " procedural needs names and 0 < min <= max");
            }

            return new ProceduralSpec(names, min, max);
        }

        private static void RequireUnique(List<EventChoice> choices, string owner)
        {
            if (choices.Select(choice => choice.ChoiceId).Distinct().Count() != choices.Count)
            {
                throw new InvalidDataException(owner + " has a duplicate choice id");
            }
        }

        private static void CheckFollowUps(List<EventDefinition> definitions)
        {
            var ids = new HashSet<string>();
            foreach (EventDefinition definition in definitions)
            {
                ContentCheck.Unique(ids, definition.EventId, "event");
            }

            var chain = definitions
                .SelectMany(definition => definition.Choices)
                .Select(choice => choice.Outcome.FollowUp)
                .OfType<FollowUp>();
            foreach (FollowUp next in chain)
            {
                ContentCheck.Known(ids, next.EventId, "event follow-up");
            }
        }

        private static TEnum ParseEnum<TEnum>(string text, string owner)
            where TEnum : struct
        {
            if (Enum.TryParse(text, true, out TEnum value) && Enum.IsDefined(typeof(TEnum), value))
            {
                return value;
            }

            throw new InvalidDataException(owner + " has unknown " + typeof(TEnum).Name + " '" + text + "'");
        }
    }
}
