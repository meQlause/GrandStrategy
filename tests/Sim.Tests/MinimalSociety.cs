using System.Collections.Generic;
using GS.Core;

namespace GS.Tests.Sim
{
    internal static class MinimalSociety
    {
        public static SocietySetup Setup(string countryId)
        {
            var needs = new Dictionary<string, double> { { "food", 1.0 }, { SocietyKeys.Jobs, 1.0 } };
            var groups = new List<GroupDefinition>
            {
                new GroupDefinition("grp", needs, new PowerEnds(1.0, 2.0), new Aspiration(0.7, 1.0)),
            };
            var emigration = new EmigrationRule("grp", new GradedBand(0.4, 0.1), 0.01);
            var flights = new List<FlightRule>();
            var extreme = new ExtremeRule(0.2, 5);
            var effects = new ConsequenceRules(new List<ProductivityRule>(), emigration, flights, extreme);
            var bands = new List<StabilityBand> { new StabilityBand("low", 0.0) };
            var tuning = new SocietyTuning(0.05, 0.02, 0.3, new SatisfactionCurve(0.3, 2.0, 2.0));
            var rules = new SocietyRules(groups, tuning, effects, new SocietyReporting(bands, 2));
            var profile = new SocialProfile(0.5, 0.6, new Dictionary<string, double> { { "grp", 1.0 } });
            return new SocietySetup(rules, new Dictionary<string, SocialProfile> { { countryId, profile } });
        }
    }
}
