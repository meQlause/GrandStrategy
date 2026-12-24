using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Effects = System.Collections.Generic.IReadOnlyList<GS.Core.ProgramEffect>;

namespace GS.Data
{
    internal static class ProgramLoader
    {
        private const string Owner = "programs";

        public static ProgramRules Load(JToken root, FinanceReferences references)
        {
            JToken? section = root[Owner];
            if (section == null)
            {
                return ProgramRules.None;
            }

            var wages = Section(section, "wages").Children<JProperty>().ToList();
            var known = KnownTargets(references);
            known.UnionWith(wages.Select(item => ProgramKeys.GroupStandard + item.Name));
            HabitRules habit = LoadHabit(section);
            DemandRules demand = LoadDemand(section, references);
            ProjectRules project = LoadProject(section, references);
            var exposure = wages.ToDictionary(item => item.Name, item => item.Value.Value<double>());
            var rules = new ProgramRules(LoadPackages(section, known));
            return rules.With(habit, demand, project).WithWages(new WageRules(exposure));
        }

        public static void CheckLevers(ProgramRules programs, IReadOnlyDictionary<string, LeverRange> ranges)
        {
            foreach (ProgramPackage package in programs.Packages)
            {
                bool isFound = ranges.TryGetValue(package.Target, out LeverRange? range);
                if (!isFound || range!.Levels.Count != package.Levels.Count)
                {
                    throw new InvalidDataException("program '" + package.Target + "' needs one level per lever level");
                }
            }
        }

        private static List<ProgramPackage> LoadPackages(JToken section, ISet<string> known)
        {
            var seen = new HashSet<string>();
            var packages = new List<ProgramPackage>();
            foreach (JToken item in ContentCheck.Items(section, "packages"))
            {
                string target = ContentCheck.Text(item, "target", Owner);
                ContentCheck.Unique(seen, target, "program");
                var levels = ContentCheck.Items(item, "levels").Select(level => LoadLevel(level, target, known));
                packages.Add(new ProgramPackage(target, levels.ToList()));
            }

            return packages;
        }

        private static HashSet<string> KnownTargets(FinanceReferences references)
        {
            var known = new HashSet<string>(references.RecipeIds)
            {
                ProgramKeys.WageShare,
                ProgramKeys.Unemployment,
                ProgramKeys.Dividend,
                ProgramKeys.FirmAid,
                ProgramKeys.HouseholdAid,
                ProgramKeys.Projects,
                ProgramKeys.Credit,
                ProgramKeys.Erosion,
                ProgramKeys.Demand,
                ProgramKeys.Hold,
                ProgramKeys.Emission,
                SocietyKeys.Jobs,
                SocietyKeys.LivingStandard,
                FinanceKeys.Leakage,
            };
            known.UnionWith(references.RecipeIds.Select(id => ProgramKeys.Workers + id));
            known.UnionWith(references.Tradable.Select(id => ProgramKeys.Subsidy + id));
            known.UnionWith(references.Tradable.Select(id => ProgramKeys.Cap + id));
            return known;
        }

        private static Effects LoadLevel(JToken level, string owner, ISet<string> known)
        {
            var effects = new List<ProgramEffect>();
            foreach (JProperty item in level.Children<JProperty>())
            {
                ContentCheck.Known(known, item.Name, "program '" + owner + "'");
                double multiplier = item.Value.Value<double?>("times") ?? 1.0;
                double years = item.Value.Value<double?>("years") ?? 0.0;
                if (multiplier <= 0.0 || years < 0.0)
                {
                    throw new InvalidDataException("program '" + owner + "' needs positive 'times' and 'years'");
                }

                double addend = item.Value.Value<double?>("add") ?? 0.0;
                effects.Add(new ProgramEffect(item.Name, multiplier, addend, years));
            }

            return effects;
        }

        private static HabitRules LoadHabit(JToken section)
        {
            JToken item = Section(section, "habit");
            double gain = ContentCheck.Fraction(item, "gainRate", "habit");
            return new HabitRules(
                gain,
                ContentCheck.Fraction(item, "fadeRate", "habit"),
                Math.Max(0.0, ContentCheck.Number(item, "weight", "habit"))
            );
        }

        private static DemandRules LoadDemand(JToken section, FinanceReferences references)
        {
            JToken item = Section(section, "demand");
            var targets = ContentCheck.Items(item, "targets").Select(id => id.Value<string>() ?? string.Empty).ToList();
            targets.ForEach(id => ContentCheck.Known(references.RecipeIds, id, "demand"));
            double heat = ContentCheck.Positive(item, "heat", "demand");
            var rules = new DemandRules(heat, ContentCheck.Positive(item, "lift", "demand"), targets);
            return rules.WithSlack(
                ContentCheck.Fraction(item, "trendRate", "demand"),
                ContentCheck.Positive(item, "idleHalf", "demand"),
                ContentCheck.Positive(item, "gapHalf", "demand")
            );
        }

        private static ProjectRules LoadProject(JToken section, FinanceReferences references)
        {
            JToken item = Section(section, "projects");
            string stock = ContentCheck.Text(item, "stock", "projects");
            ContentCheck.Known(references.StockIds, stock, "projects");
            string recipe = ContentCheck.Text(item, "investmentRecipe", "projects");
            ContentCheck.Known(references.RecipeIds, recipe, "projects");
            double yield = ContentCheck.Positive(item, "yield", "projects");
            return new ProjectRules(stock, yield, recipe, ContentCheck.Positive(item, "elasticity", "projects"));
        }

        private static JToken Section(JToken section, string key) =>
            section[key] ?? throw new InvalidDataException("programs needs '" + key + "'");
    }
}
