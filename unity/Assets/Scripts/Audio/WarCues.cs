using GS.Sim;

namespace GS.Unity.Audio
{
    internal static class WarCues
    {
        public static string Name(WarEvent entry, string player)
        {
            bool isOwn = entry.CountryId == player || entry.OtherId == player;
            bool isStaged = entry.Kind == WarEventKind.Captured;
            if (isStaged || (!isOwn && !IsWorldWide(entry.Kind)))
            {
                return string.Empty;
            }

            string cue = "WarEventKind." + entry.Kind;
            if (entry.Kind != WarEventKind.Conquest)
            {
                return cue;
            }

            return cue + (entry.CountryId == player ? " (pemain menang)" : " (pemain kalah)");
        }

        private static bool IsWorldWide(WarEventKind kind) =>
            kind == WarEventKind.NuclearThreat
            || kind == WarEventKind.NuclearTactical
            || kind == WarEventKind.NuclearStrategic
            || kind == WarEventKind.SecondStrike;
    }
}
