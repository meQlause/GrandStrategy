using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    public sealed class WarOption
    {
        internal WarOption(Candidate candidate, double capital, double money)
        {
            Money = money;
            Move = candidate.Edit.War!;
            Cost = candidate.Cost;
            CanAfford = capital >= candidate.Cost;
        }

        public WarMove Move { get; }

        public double Cost { get; }

        public double Money { get; }

        public bool CanAfford { get; }
    }
}
