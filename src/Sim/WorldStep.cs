using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class WorldStep
    {
        internal WorldStep(Simulation truth)
        {
            Truth = truth;
            Shown = truth.Fork();
            Week = truth.CurrentWeek;
        }

        public Simulation Shown { get; }

        public long Week { get; }

        public IReadOnlyList<WeekView> Weeks { get; internal set; } = new List<WeekView>();

        public IReadOnlyList<string> News { get; internal set; } = new List<string>();

        public YearSnapshotEventArgs? Year { get; internal set; }

        internal Simulation Truth { get; }

        internal int Borrowers { get; set; }
    }
}
