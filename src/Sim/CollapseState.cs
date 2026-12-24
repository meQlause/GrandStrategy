using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;

namespace GS.Sim
{
    internal sealed class CollapseState : Forkable
    {
        public CollapseState(string countryId)
        {
            CountryId = countryId;
        }

        public string CountryId { get; }

        public PayStress Stress { get; set; } = PayStress.None;

        public CollapseStage Stage { get; set; }

        public int WarnedMonths { get; set; }

        public CapitalFight? Fight { get; set; }

        public List<string> Rebels { get; private set; } = new List<string>();

        public int QuietUntil { get; set; }

        public int FallenYear { get; set; }

        protected override void Rewire(ForkMap map)
        {
            Fight = map.Fork(Fight);
            Rebels = map.Copy(Rebels, list => list.ToList());
        }
    }
}
