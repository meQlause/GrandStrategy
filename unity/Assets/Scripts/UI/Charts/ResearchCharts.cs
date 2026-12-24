using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class ResearchCharts
    {
        private const int Screen = 3;
        private const string Category = "teknologi";
        private const float TopTier = 5f;

        public static IReadOnlyList<SectionEntry> All { get; } =
            new[] { ChartSections.Left(Screen, 0, Knowledge), ChartSections.Left(Screen, 1, Machines) };

        private static void Knowledge(RectTransform column, SectionContext context)
        {
            var spec = new ChartSpec("Teknologi dibanding tetangga", ChartUnit.Score);
            LineChart.Add(column, spec, ChartData.Compare(context, ChartKeys.Category(Category)));
            if (context.Sim?.Tech != null)
            {
                Branches(column, context);
                return;
            }

            SectionKit.Heading(column, "Tingkat tiap cabang");
            var tiers = context.Snapshot?.TechTiers ?? new Dictionary<string, int>();
            foreach (KeyValuePair<string, int> item in tiers.OrderByDescending(entry => entry.Value))
            {
                var row = new BarValue(ChartData.Name(item.Key), item.Value, item.Value / TopTier);
                BarRows.Share(column, row);
            }
        }

        private static void Branches(RectTransform column, SectionContext context)
        {
            TechBoard board = context.Sim.Tech;
            SectionKit.Heading(column, "Bagian pohon yang dikuasai");
            var open = Enumerable.Range(0, board.Tree.Branches.Count).Where(branch => TechRail.IsOpen(board, branch));
            foreach (int branch in open.OrderByDescending(item => TechRail.ShareOf(board, context.Player, item)))
            {
                float share = TechRail.ShareOf(board, context.Player, branch);
                string name = board.Tree.Branches[branch].ShortName;
                BarRows.Share(column, new BarValue(name, share, share) { Unit = ChartUnit.Percent });
            }
        }

        private static void Machines(RectTransform column, SectionContext context)
        {
            StatBoxes.Add(
                column,
                new[]
                {
                    ChartData.Stat(context, "Tingkat AI", ChartKeys.AiLevel, ChartUnit.Number),
                    ChartData.Stat(context, "Otomasi kerja", ChartKeys.Automation, ChartUnit.Percent),
                    ChartData.Stat(context, "Stok cip", ChartKeys.Stock("cip"), ChartUnit.Amount),
                }
            );
            var compute = ChartData.Series(context, ChartKeys.Stock("komputasi"), "Komputasi");
            LineChart.Add(column, new ChartSpec("Kapasitas komputasi", ChartUnit.Amount), new[] { compute });
            var automation = ChartData.Series(context, ChartKeys.Automation, "Otomasi");
            var jobs = ChartData.Series(context, ChartKeys.Unemployment, "Pengangguran");
            LineChart.Add(column, new ChartSpec("Dampak otomasi", ChartUnit.Percent), new[] { automation, jobs });
        }
    }
}
