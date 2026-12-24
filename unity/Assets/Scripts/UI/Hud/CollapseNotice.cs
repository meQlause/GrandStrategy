using System.Collections.Generic;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class CollapseNotice
    {
        public static void Add(SectionContext context, HudNoticeEvents events, List<HudNotice> found)
        {
            CollapseReading collapse = context.Sim.ReadCollapse(context.Player);
            switch (collapse.Stage)
            {
                case CollapseStage.UnpaidArmy:
                    string unpaid = $"{collapse.Stress.ShortPay:P0} gaji tak terbayar";
                    found.Add(new HudNotice("anggaran", "Gaji tentara menunggak", unpaid) { Open = events.Debt });
                    break;
                case CollapseStage.RestlessRegions:
                    found.Add(Urgent("Daerah bergolak", Regions(collapse), events.Debt));
                    break;
                case CollapseStage.Breaking:
                    found.Add(Urgent("Di ambang pecah", $"Perang dalam {collapse.MonthsLeft} bulan", events.Debt));
                    break;
                case CollapseStage.InternalWar:
                    string force = collapse.IsCapitalFight ? "Pemberontak di ibu kota" : "Daerah memberontak";
                    found.Add(Urgent("Perang di dalam negeri", force, events.War));
                    break;
            }
        }

        private static string Regions(CollapseReading collapse) =>
            collapse.AtRisk.Count > 0 ? $"{collapse.AtRisk.Count} provinsi ingin lepas" : "Pasukan terus berkurang";

        private static HudNotice Urgent(string title, string line, System.Action open) =>
            new HudNotice("peringatan", title, line) { IsUrgent = true, Open = open };
    }
}
