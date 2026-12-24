using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class DemandRules
    {
        public DemandRules(double heat, double lift, IReadOnlyList<string> targets)
        {
            Heat = heat;
            Lift = lift;
            Targets = targets;
        }

        public static DemandRules None { get; } = new DemandRules(0.0, 0.0, Array.Empty<string>());

        public double Heat { get; }

        public double Lift { get; }

        public IReadOnlyList<string> Targets { get; }

        public double TrendRate { get; private set; }

        public double IdleHalf { get; private set; } = 1.0;

        public double GapHalf { get; private set; } = 1.0;

        public DemandRules WithSlack(double trendRate, double idleHalf, double gapHalf)
        {
            return new DemandRules(Heat, Lift, Targets)
            {
                TrendRate = trendRate,
                IdleHalf = idleHalf,
                GapHalf = gapHalf,
            };
        }

        public double Slack(double idleShare, double gap)
        {
            double idle = Math.Max(0.0, idleShare) / IdleHalf;
            double drop = Math.Max(0.0, gap) / GapHalf;
            double total = idle + drop;
            return total / (1.0 + total);
        }
    }
}
