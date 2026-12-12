using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class PlayerCommand
    {
        public long Week { get; set; }

        public PlayerCommandKind Kind { get; set; }

        public string CountryId { get; set; } = string.Empty;

        public string TargetId { get; set; } = string.Empty;

        public string ExtraId { get; set; } = string.Empty;

        public bool Flag { get; set; }

        public int Tier { get; set; }

        public Dictionary<string, int> Steps { get; } = new Dictionary<string, int>();
    }
}
