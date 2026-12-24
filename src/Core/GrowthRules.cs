using System.Collections.Generic;
using Column = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class GrowthRules
    {
        public GrowthRules(GrowthPace pace, GrowthPolicy policy, GrowthShocks shocks)
        {
            Pace = pace;
            Policy = policy;
            Shocks = shocks;
        }

        public static GrowthRules None { get; } = Inactive();

        public GrowthPace Pace { get; }

        public GrowthPolicy Policy { get; }

        public GrowthShocks Shocks { get; }

        public Column Income { get; private set; } = new Dictionary<string, double>();

        public Column Momentum { get; private set; } = new Dictionary<string, double>();

        public IReadOnlyList<GrowthSpill> Spills { get; private set; } = new List<GrowthSpill>();

        public bool IsActive => Pace.FrontierIncome > 0.0;

        public GrowthRules WithStart(Column income, Column momentum, IReadOnlyList<GrowthSpill> spills)
        {
            return new GrowthRules(Pace, Policy, Shocks)
            {
                Income = income,
                Momentum = momentum,
                Spills = spills,
            };
        }

        private static GrowthRules Inactive()
        {
            var pace = new GrowthPace(0.0, 0.0, 0.0, 1.0);
            var policy = new GrowthPolicy(new List<GrowthDriver>(), 0.0, 0.0);
            return new GrowthRules(pace, policy, new GrowthShocks(0.0, 0.0, 0.0, 0.0));
        }
    }
}
