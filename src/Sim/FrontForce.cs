using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class FrontForce
    {
        internal FrontForce(string countryId, IReadOnlyList<string> held, string goalId)
        {
            CountryId = countryId;
            Held = held;
            GoalId = goalId;
        }

        public string CountryId { get; }

        public IReadOnlyList<string> Held { get; }

        public string GoalId { get; }

        public bool CanPush => GoalId.Length > 0;

        public double Troops { get; internal set; }

        public double Fleet { get; internal set; }

        public double Aircraft { get; internal set; }

        public double Missiles { get; internal set; }
    }
}
