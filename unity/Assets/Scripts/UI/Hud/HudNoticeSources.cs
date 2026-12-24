using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class HudNoticeSources
    {
        public static IReadOnlyList<HudNotice> Read(SectionContext context, HudNoticeEvents events)
        {
            var found = new List<HudNotice>();
            if (context.Sim == null)
            {
                return found;
            }

            Decisions(context, events, found);
            var war = context.Session.ReadCountry(context.Player)?.War;
            if (war != null && war.AtWar)
            {
                string enemy = "Melawan " + context.NameOf(war.OpponentId);
                found.Add(new HudNotice("front", "Sedang perang", enemy) { IsUrgent = true, Open = events.War });
            }

            Occupations(context, events, found);
            CollapseNotice.Add(context, events, found);
            found.Add(new HudNotice("peringatan", "Penasihat", "Lihat saran") { Open = events.Advisor });
            found.Add(new HudNotice("kronik", "Kronik", Latest(context)) { Open = events.Chronicle });
            return found;
        }

        private static void Occupations(SectionContext context, HudNoticeEvents events, List<HudNotice> found)
        {
            foreach (OccupationReading item in context.Sim.ReadOccupations())
            {
                if (item.OccupiedId == context.Player)
                {
                    string occupier = "Oleh " + context.NameOf(item.OccupierId);
                    found.Add(new HudNotice("peringatan", "Diduduki", occupier) { IsUrgent = true, Open = events.Peace });
                }
                else if (item.OccupierId == context.Player)
                {
                    string title = "Menduduki " + context.NameOf(item.OccupiedId);
                    found.Add(new HudNotice("sasaran", title, "Tentukan nasibnya") { Open = events.Peace });
                }
            }
        }

        private static void Decisions(SectionContext context, HudNoticeEvents events, List<HudNotice> found)
        {
            PendingChoice pending = context.Sim.Choices.PendingEvents().FirstOrDefault();
            if (pending != null)
            {
                string title = ChartData.Name(pending.Label);
                found.Add(Urgent("kejadian", title, events.Event));
            }

            if (context.Sim.Choices.PeaceOffers(context.Player).Count > 0)
            {
                found.Add(Urgent("damai", "Tawaran damai", events.Peace));
            }

            var open = context.Sim.ResearchDirections(context.Player).FirstOrDefault(item => item.Chosen.Length == 0);
            if (open != null)
            {
                string branch = ChartData.Name(open.BranchId) + " selesai";
                found.Add(new HudNotice("riset", branch, "Pilih arah rancangan") { Open = events.Research });
            }

            if (context.Sim.PendingDiplomacyOffers(context.Player).Count > 0)
            {
                found.Add(Urgent("pakta_dagang", "Tawaran pakta", events.Offers));
            }

            if (context.Sim.Choices.CrisisOptions(context.Player).Count > 0)
            {
                found.Add(Urgent("anggaran", "Krisis utang", events.Debt));
            }
        }

        private static HudNotice Urgent(string icon, string title, System.Action open) =>
            new HudNotice(icon, title, "Butuh keputusanmu") { IsUrgent = true, Open = open };

        private static string Latest(SectionContext context)
        {
            var year = context.Session.LatestYear;
            var mine = context.Session.ReadCountry(context.Player);
            if (year == null || mine == null)
            {
                return "Era baru dimulai";
            }

            return mine.GameEvents.Count > 0
                ? $"{year.Year} · {ChartData.Name(mine.GameEvents[0].Label)}"
                : $"{year.Year} · peringkat #{mine.Ranking.Rank}";
        }
    }
}
