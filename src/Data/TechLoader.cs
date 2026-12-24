using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Research;
using Newtonsoft.Json.Linq;
using Needs = System.Collections.Generic.IReadOnlyList<System.Collections.Generic.IReadOnlyList<string>>;

namespace GS.Data
{
    internal static class TechLoader
    {
        private const string Owner = "technologies";

        public static TechContent? Load(string directory, JToken research, IReadOnlyList<ResearchBranch> lines)
        {
            JToken? root = ContentFiles.ReadOptional(directory, ContentFiles.Technologies);
            JToken? tuning = research["tree"];
            if (root == null || tuning == null)
            {
                return null;
            }

            var branches = ContentCheck.Items(root, "branches").Select(LoadBranch).ToList();
            var technologies = ContentCheck.Items(root, "technologies").Select(LoadTechnology).ToList();
            var families = ContentCheck.Items(root, "families").Select(LoadFamily).ToList();
            TechRules rules = TechRulesLoader.Load(tuning, lines);
            var content = new TechContent(rules, branches, technologies, families) { StartGroups = LoadGroups(root) };
            TechCheck.Run(content);
            return content;
        }

        private static Dictionary<string, ISet<string>> LoadGroups(JToken root)
        {
            JToken section = root["startGroups"] ?? throw new InvalidDataException(Owner + " needs 'startGroups'");
            return section
                .Children<JProperty>()
                .ToDictionary(
                    item => item.Name,
                    item => (ISet<string>)new HashSet<string>(item.Value.Select(id => (string)id!))
                );
        }

        private static TechBranch LoadBranch(JToken item)
        {
            string id = ContentCheck.Text(item, "id", Owner);
            var lanes = ContentCheck
                .Items(item, "lanes")
                .Select(lane => new TechLane(ContentCheck.Text(lane, "id", id), ContentCheck.Text(lane, "name", id)))
                .ToList();
            return new TechBranch(id, ContentCheck.Text(item, "name", id), lanes)
            {
                ShortName = ContentCheck.Text(item, "short", id),
                OpensAt = item["opensAt"] == null ? 0.0 : ContentCheck.Number(item, "opensAt", id),
            };
        }

        private static TechDefinition LoadTechnology(JToken item)
        {
            string id = ContentCheck.Text(item, "id", Owner);
            double year = ContentCheck.Number(item, "year", id);
            return new TechDefinition(id, ContentCheck.Text(item, "name", id), LoadPlace(item, id), year)
            {
                Design = LoadDesign(item, id),
                Needs = LoadNeeds(item),
                Start = LoadStart(item["start"]),
                IsVisible = (bool?)item["visible"] ?? false,
            };
        }

        private static TechFamily LoadFamily(JToken item)
        {
            string id = ContentCheck.Text(item, "id", Owner);
            var names = ContentCheck.Items(item, "names").Select(name => LoadName(name, id)).ToList();
            return new TechFamily(id, LoadPlace(item, id), names, LoadDesign(item, id))
            {
                Needs = LoadNeeds(item),
                IsVisible = (bool?)item["visible"] ?? false,
            };
        }

        private static TechName LoadName(JToken item, string owner) =>
            new TechName(
                ContentCheck.Text(item, "id", owner),
                ContentCheck.Text(item, "name", owner),
                (bool?)item["risky"] ?? false
            );

        private static TechPlace LoadPlace(JToken item, string owner) =>
            new TechPlace(ContentCheck.Text(item, "branch", owner), ContentCheck.Text(item, "lane", owner));

        private static TechStart? LoadStart(JToken? item) =>
            item == null
                ? null
                : new TechStart(
                    (double?)item["income"] ?? double.PositiveInfinity,
                    (string?)item["group"] ?? string.Empty
                );

        private static Needs LoadNeeds(JToken item)
        {
            JToken? section = item["needs"];
            return section == null
                ? Array.Empty<IReadOnlyList<string>>()
                : section
                    .Select(group => (IReadOnlyList<string>)group.Select(id => (string)id!).ToList())
                    .ToList();
        }

        private static TechDesign LoadDesign(JToken item, string owner)
        {
            var axes = (item["axes"] ?? throw new InvalidDataException(owner + " needs 'axes'"))
                .Select(axis => (string)axis!)
                .ToList();
            var directions = ContentCheck.Items(item, "directions").Select(LoadDirection).ToList();
            var effects = ContentCheck.Items(item, "effects").Select(effect => LoadEffect(effect, owner)).ToList();
            return new TechDesign(axes, directions, effects);
        }

        private static TechDirection LoadDirection(JToken item)
        {
            string id = ContentCheck.Text(item, "id", "technology direction");
            var weights = ContentCheck.Items(item, "weights").Select(value => (double)value).ToList();
            JToken? drawback = item["drawback"];
            return new TechDirection(id, ContentCheck.Text(item, "name", id), weights)
            {
                Gain = (string?)item["gain"] ?? string.Empty,
                Loss = (string?)item["loss"] ?? string.Empty,
                Drawback = drawback == null ? null : LoadEffect(drawback, id),
            };
        }

        private static TechEffect LoadEffect(JToken item, string owner) =>
            new TechEffect(
                ContentCheck.Text(item, "channel", owner),
                (double?)item["points"] ?? throw new InvalidDataException(owner + " effect needs 'points'"),
                (int?)item["axis"] ?? 0
            );
    }
}
