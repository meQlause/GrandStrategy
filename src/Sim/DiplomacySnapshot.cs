using System;
using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class DiplomacySnapshot
    {
        public static DiplomacySnapshot Empty { get; } = new DiplomacySnapshot();

        public int AllianceCount { get; internal set; }

        public int TradePactCount { get; internal set; }

        public int OrganizationCount { get; internal set; }

        public int PendingOfferCount { get; internal set; }

        public IReadOnlyList<string> Allies { get; internal set; } = Array.Empty<string>();

        public IReadOnlyList<string> TradePartners { get; internal set; } = Array.Empty<string>();

        public IReadOnlyList<string> OrganizationNames { get; internal set; } = Array.Empty<string>();

        public IReadOnlyList<DiplomacyRecord> Events { get; internal set; } = Array.Empty<DiplomacyRecord>();
    }
}
