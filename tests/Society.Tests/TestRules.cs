using System.Collections.Generic;
using GS.Core;

namespace GS.Tests.Society
{
    internal static class TestRules
    {
        public static SocietyTuning Tuning { get; } =
            new SocietyTuning(0.1, 0.05, 0.5, new SatisfactionCurve(0.5, 2.0, 2.0));

        public static GroupDefinition Workers { get; } = Group("workers", 3, 0.1);

        public static GroupDefinition Elite { get; } = Group("elite", 1, 5.0);

        public static SocialProfile Profile(double direction)
        {
            var shares = new Dictionary<string, double> { { "workers", 0.8 }, { "elite", 0.2 } };
            return new SocialProfile(direction, 0.6, shares);
        }

        public static SocietyRules Rules()
        {
            var targets = new List<string> { "farm" };
            var productivity = new List<ProductivityRule>
            {
                new ProductivityRule(SocietyKeys.Stability, new GradedBand(0.5, 0.1), targets, 0.6),
                new ProductivityRule("elite", new GradedBand(0.5, 0.1), new List<string> { "invest" }, 0.2),
            };
            var emigration = new EmigrationRule("workers", new GradedBand(0.4, 0.0), 0.1);
            var extreme = new ExtremeRule(0.5, 3);
            var effects = new ConsequenceRules(productivity, emigration, new List<FlightRule>(), extreme);
            var bands = new List<StabilityBand> { new StabilityBand("low", 0.0), new StabilityBand("high", 0.5) };
            var groups = new List<GroupDefinition> { Workers, Elite };
            return new SocietyRules(groups, Tuning, effects, new SocietyReporting(bands, 2));
        }

        private static GroupDefinition Group(string id, double food, double authoritarian)
        {
            var needs = new Dictionary<string, double> { { "food", food } };
            if (id == "workers")
            {
                needs[SocietyKeys.Jobs] = 1.0;
            }

            var power = new PowerEnds(id == "workers" ? 1.0 : 0.5, authoritarian);
            return new GroupDefinition(id, needs, power, new Aspiration(0.6, 1.0));
        }
    }
}
