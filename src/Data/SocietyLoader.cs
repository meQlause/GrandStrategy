using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class SocietyLoader
    {
        public static SocietySetup Load(JToken world, JToken countries, ISet<string> recipeIds, PopulationRules rules)
        {
            JToken section = world["society"] ?? throw new InvalidDataException("world.json needs 'society'");
            var needIds = new HashSet<string>(rules.Needs.Select(need => need.StockId))
            {
                SocietyKeys.Jobs,
                SocietyKeys.LivingStandard,
                SocietyKeys.AfterTax,
                SocietyKeys.Integration,
                SocietyKeys.Security,
            };
            List<GroupDefinition> groups = GroupLoader.Load(section, needIds);
            var groupIds = new HashSet<string>(groups.Select(group => group.GroupId));
            var metricIds = new HashSet<string>(groupIds) { SocietyKeys.Stability };
            ConsequenceRules consequences = ConsequenceLoader.Load(section, metricIds, recipeIds);
            SocietyTuning tuning = LoadTuning(section);
            SocietyReporting reporting = LoadReporting(section);
            var society = new SocietyRules(groups, tuning, consequences, reporting);
            SocietyRules governed = society.WithGovernance(LoadCorruption(section), LoadDrift(section, groupIds));
            return new SocietySetup(governed, ProfileLoader.Load(countries, groupIds));
        }

        private static CorruptionRules LoadCorruption(JToken section)
        {
            JToken? item = section["corruption"];
            if (item == null)
            {
                return CorruptionRules.None;
            }

            double rise = ContentCheck.Rate(item, "riseRate", "corruption");
            double decay = ContentCheck.Rate(item, "decayRate", "corruption");
            double bureau = ContentCheck.Number(item, "bureaucracyWeight", "corruption");
            double maxLeak = ContentCheck.Fraction(item, "maxLeakage", "corruption");
            if (bureau < 0.0)
            {
                throw new InvalidDataException("corruption bureaucracyWeight must not be negative");
            }

            double instability = item.Value<double?>("instabilityWeight") ?? 0.0;
            double reformist = item.Value<double?>("reformistDecay") ?? 0.0;
            double initial = item.Value<double?>("initialScale") ?? 0.0;
            return new CorruptionRules(rise, decay, bureau, maxLeak).WithFactors(instability, reformist, initial);
        }

        private static DirectionDriftRules LoadDrift(JToken section, ISet<string> groupIds)
        {
            JToken? item = section["directionDrift"];
            if (item == null)
            {
                return DirectionDriftRules.None;
            }

            double liberty = ContentCheck.Rate(item, "libertyRate", "directionDrift");
            double automation = ContentCheck.Rate(item, "automationRate", "directionDrift");
            double threshold = ContentCheck.Fraction(item, "stabilityThreshold", "directionDrift");
            double instability = ContentCheck.Rate(item, "instabilityRate", "directionDrift");
            string? military = item.Value<string>("militaryGroup");
            if (!string.IsNullOrEmpty(military))
            {
                ContentCheck.Known(groupIds, military, "directionDrift");
            }

            var rules = new DirectionDriftRules(liberty, automation, threshold, instability);
            return rules.WithMilitaryGroup(military ?? string.Empty);
        }

        private static SocietyTuning LoadTuning(JToken section)
        {
            double adaptation = ContentCheck.Rate(section, "adaptationRate", "society");
            double stability = ContentCheck.Rate(section, "stabilityRate", "society");
            double absolute = ContentCheck.Rate(section, "absoluteWeight", "society");
            double gain = ContentCheck.Positive(section, "gain", "society");
            double half = ContentCheck.Positive(section, "standardHalf", "society");
            double standardRate = ContentCheck.Rate(section, "standardAdaptationRate", "society");
            return new SocietyTuning(adaptation, standardRate, stability, new SatisfactionCurve(absolute, gain, half));
        }

        private static bool IsAscending(List<StabilityBand> bands)
        {
            return bands.Count > 0
                && bands[0].Minimum <= 0.0
                && bands.Zip(bands.Skip(1), (low, high) => low.Minimum < high.Minimum).All(isAscending => isAscending);
        }

        private static SocietyReporting LoadReporting(JToken section)
        {
            var bands = new List<StabilityBand>();
            foreach (JToken item in ContentCheck.Items(section, "bands"))
            {
                string name = ContentCheck.Text(item, "name", "band");
                bands.Add(new StabilityBand(name, ContentCheck.Fraction(item, "min", "band '" + name + "'")));
            }

            if (!IsAscending(bands))
            {
                throw new InvalidDataException("society bands must start at 0 and ascend");
            }

            int size = ContentCheck.Count(section, "traceSize", "society");
            return new SocietyReporting(bands, size);
        }
    }
}
