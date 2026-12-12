using System;
using System.Collections.Generic;
using DiplomacyEventList = System.Collections.Generic.IReadOnlyList<GS.Sim.DiplomacyRecord>;
using Snapshots = System.Collections.Generic.IReadOnlyList<GS.Sim.CountrySnapshot>;
using WarEventList = System.Collections.Generic.IReadOnlyList<GS.Sim.WarEvent>;

namespace GS.Sim
{
    public sealed class YearSnapshotEventArgs : EventArgs
    {
        public YearSnapshotEventArgs(int year, Snapshots countries, WarEventList warEvents)
        {
            Year = year;
            Countries = countries;
            WarEvents = warEvents;
        }

        public int Year { get; }

        public IReadOnlyList<CountrySnapshot> Countries { get; }

        public IReadOnlyList<WarEvent> WarEvents { get; }

        public DiplomacyEventList DiplomacyEvents { get; internal set; } = new List<DiplomacyRecord>();

        public IReadOnlyList<string> DominanceEvents { get; internal set; } = new List<string>();

        public IReadOnlyList<string> SecessionEvents { get; internal set; } = new List<string>();

        public ClimateReading Climate { get; internal set; } = ClimateReading.Empty;
    }
}
