using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Unity.Audio
{
    internal static class YearCues
    {
        private const string AiStock = "ai_level";

        public static IEnumerable<string> Read(YearSnapshotEventArgs year, string player, SoundRules rules)
        {
            CountrySnapshot own = year.Countries.FirstOrDefault(snap => snap.CountryId == player);
            if (own == null)
            {
                return Enumerable.Empty<string>();
            }

            return Actors(own, year.Year)
                .Concat(own.GameEvents.Select(entry => "event:" + entry.EventId))
                .Concat(Diplomacy(year, player, rules));
        }

        public static int AiLevel(YearSnapshotEventArgs year, string player)
        {
            CountrySnapshot own = year.Countries.FirstOrDefault(snap => snap.CountryId == player);
            return own == null || !own.TechTiers.TryGetValue(AiStock, out int tier) ? 0 : tier;
        }

        private static IEnumerable<string> Actors(CountrySnapshot own, int year)
        {
            foreach (ActorEvent entry in own.Actors.Events.Where(item => item.Year == year))
            {
                bool isPolicy = entry.Kind == ActorEventKind.PolicyAdopted;
                yield return "ActorEventKind." + entry.Kind + (isPolicy ? " (pemain)" : string.Empty);
            }
        }

        private static IEnumerable<string> Diplomacy(YearSnapshotEventArgs year, string player, SoundRules rules)
        {
            foreach (DiplomacyRecord entry in year.DiplomacyEvents)
            {
                if (entry.ActorId != player && entry.TargetId != player)
                {
                    continue;
                }

                RecordCue? match = rules.diplomacy.FirstOrDefault(item => item.record == Kind(entry.Kind));
                if (match != null)
                {
                    yield return match.cue;
                }
                else if (entry.Kind == "tawaran" && entry.TargetId == player)
                {
                    yield return "diplomasi:tawaran_masuk";
                }
            }
        }

        private static string Kind(string kind) => kind == "organisasi_dibentuk" ? "organisasi_baru" : kind;
    }
}
