using System;
using System.Collections.Generic;
using GS.Research;

namespace GS.Tests.Research
{
    internal static class TestCatalog
    {
        public static ResearchTuning Tuning { get; } = NewTuning();

        public static ResearchBranch Warhead { get; } = NewWarhead();

        public static ResearchBranch Reactor { get; } =
            new ResearchBranch("reactor", new[] { Tier(12, 1.0, 1.0, 1.0) }, new List<DirectionDefinition>());

        public static ResearchBranch Wide { get; } = NewWide();

        public static ResearchLinks Links { get; } =
            new ResearchLinks("edu", "money", 0, Array.Empty<MilitaryEffect>());

        public static ResearchCatalog Catalog { get; } = new ResearchCatalog(Tuning, new[] { Warhead, Reactor }, Links);

        public static ResearchInput Input(double educated, double money)
        {
            return new ResearchInput(educated, money, 0.0, 1.0);
        }

        private static ResearchBranch NewWide()
        {
            var range = new GainRange(1.0, 3.0);
            var gains = new Dictionary<string, GainRange>
            {
                ["power"] = range,
                ["speed"] = range,
                ["reach"] = range,
            };
            var tiers = new[] { new TierDefinition(10, "first", gains), new TierDefinition(40, "second", gains) };
            return new ResearchBranch("wide", tiers, new List<DirectionDefinition>());
        }

        private static ResearchTuning NewTuning()
        {
            var levels = new[] { new BudgetLevel("low", 0.005), new BudgetLevel("high", 0.02) };
            return new ResearchTuning(new PeopleRates(0.05, 0.5, 1.0), new MoneyRates(2.0, 1.5), 0.3, levels);
        }

        private static ResearchBranch NewWarhead()
        {
            var tiers = new[] { Tier(10, 1.0, 1.0, 1.0), Tier(40, 3.0, 1.5, 2.0) };
            var styles = new[] { Direction("balanced", 1.0, 1.0, 1.0), Direction("heavy", 1.6, 0.7, 0.7) };
            return new ResearchBranch("warhead", tiers, styles);
        }

        private static TierDefinition Tier(double threshold, double power, double speed, double reach)
        {
            var gains = new Dictionary<string, GainRange>
            {
                ["power"] = new GainRange(power, power),
                ["speed"] = new GainRange(speed, speed),
                ["reach"] = new GainRange(reach, reach),
            };
            return new TierDefinition(threshold, "tier_" + threshold, gains);
        }

        private static DirectionDefinition Direction(string name, double power, double speed, double reach)
        {
            var weights = new Dictionary<string, double>
            {
                ["power"] = power,
                ["speed"] = speed,
                ["reach"] = reach,
            };
            return new DirectionDefinition(name, weights);
        }
    }
}
