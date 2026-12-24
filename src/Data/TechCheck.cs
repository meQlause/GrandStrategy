using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Research;

namespace GS.Data
{
    internal static class TechCheck
    {
        public static void Run(TechContent content)
        {
            var known = new HashSet<string>();
            foreach (string id in content.Technologies.Select(item => item.TechId))
            {
                ContentCheck.Unique(known, id, "technology");
            }

            foreach (string id in content.Families.SelectMany(item => item.Names).Select(item => item.TechId))
            {
                ContentCheck.Unique(known, id, "technology");
            }

            foreach (string id in content.Families.Select(item => item.FamilyId))
            {
                ContentCheck.Unique(known, id, "technology family");
            }

            CheckLinks(content, known);
            foreach (TechDefinition item in content.Technologies)
            {
                CheckPlace(content, item.Place, item.TechId);
                CheckDesign(content, item.Design, item.TechId);
            }

            foreach (TechFamily item in content.Families)
            {
                CheckPlace(content, item.Place, item.FamilyId);
                CheckDesign(content, item.Design, item.FamilyId);
            }
        }

        private static void CheckLinks(TechContent content, ISet<string> known)
        {
            var needs = content.Technologies.SelectMany(item => item.Needs);
            foreach (string id in needs.Concat(content.Families.SelectMany(item => item.Needs)).SelectMany(ids => ids))
            {
                ContentCheck.Known(known, id, "technology needs");
            }

            foreach (string id in content.Rules.Lines.Keys)
            {
                ContentCheck.Known(known, id, "technology lines");
            }
        }

        private static void CheckPlace(TechContent content, TechPlace place, string owner)
        {
            TechBranch? branch = content.Branches.FirstOrDefault(item => item.BranchId == place.BranchId);
            if (branch == null || branch.LaneIndex(place.LaneId) < 0)
            {
                throw new InvalidDataException(owner + " has an unknown branch or lane");
            }
        }

        private static void CheckDesign(TechContent content, TechDesign design, string owner)
        {
            var channels = new HashSet<string>(content.Rules.Channels.Select(item => item.ChannelId));
            var drawbacks = design.Directions.Where(item => item.Drawback != null).Select(item => item.Drawback!);
            foreach (TechEffect effect in design.Effects.Concat(drawbacks))
            {
                ContentCheck.Known(channels, effect.ChannelId, owner);
                if (effect.Axis < 0 || effect.Axis >= design.Axes.Count)
                {
                    throw new InvalidDataException(owner + " has an effect on an unknown axis");
                }
            }

            if (design.Directions.Count == 0 || design.Directions.Any(item => item.Weights.Count != design.Axes.Count))
            {
                throw new InvalidDataException(owner + " needs directions with one weight per axis");
            }
        }
    }
}
