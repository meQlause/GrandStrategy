using System;
using Levers = System.Collections.Generic.IReadOnlyList<GS.Core.PolicyLever>;
using Options = System.Collections.Generic.IReadOnlyList<GS.Core.CrisisOption>;

namespace GS.Core
{
    public sealed class PolicyRules
    {
        public PolicyRules(Levers levers, Options options, PolicyCosts costs, PackageRules packages)
        {
            Levers = levers;
            Options = options;
            DelayMonths = (costs ?? throw new ArgumentNullException(nameof(costs))).DelayMonths;
            CostScale = costs.CostScale;
            Packages = packages;
        }

        public Levers Levers { get; }

        public Options Options { get; }

        public PowerEnds DelayMonths { get; }

        public PowerEnds CostScale { get; }

        public PackageRules Packages { get; }

        public EmergencyRules Emergency { get; private set; } = EmergencyRules.Always;

        public PolicyRules WithEmergency(EmergencyRules emergency) =>
            new PolicyRules(Levers, Options, new PolicyCosts(DelayMonths, CostScale), Packages)
            {
                Emergency = emergency,
            };
    }
}
