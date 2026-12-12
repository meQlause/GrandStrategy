using System;

namespace GS.Core
{
    public sealed class AgendaGoal
    {
        public AgendaGoal(string id, string metric, double direction, double requiredGain)
        {
            GoalId = id;
            Metric = metric;
            Direction = direction;
            RequiredGain = requiredGain;
        }

        public string GoalId { get; }

        public string Metric { get; }

        public double Direction { get; }

        public double RequiredGain { get; }

        public bool IsMet(double before, double now)
        {
            return Math.Sign(Direction) * (now - before) >= RequiredGain;
        }
    }
}
