using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class LeverSections
    {
        public static IReadOnlyList<SectionEntry> All { get; } =
            new[]
            {
                Levers(
                    0,
                    1,
                    "budget:kesehatan",
                    "budget:pendidikan",
                    "budget:kesejahteraan",
                    "social:ubi",
                    "migration:immigration"
                ),
                Levers(0, 2, "governance:civil_liberty", "governance:bureaucracy", "climate:carbon_tax"),
                Levers(
                    1,
                    0,
                    "tax:income",
                    "tax:consumption",
                    "tax:corporate",
                    "budget:infrastruktur",
                    "budget:investasi",
                    "economy:quality_standard"
                ),
                ChartSections.Right(1, 1, DebtColumn),
                ChartSections.Right(1, 2, LeverColumns.Tariffs),
                Levers(2, 0, "budget:militer", "military:mobilization", "military:quality"),
                Levers(2, 1, "military:quality", "budget:militer", "reserve:barang_industri", "reserve:energi"),
                ChartSections.Right(2, 2, WarRows.Front),
                ChartSections.Right(2, 3, WarRows.Peace),
                ChartSections.Right(3, 0, ResearchColumn),
                Levers(3, 1, "research:budget", "ai:program"),
                ChartSections.Right(4, 0, DiplomacyRows.Add),
                ChartSections.Left(4, 1, OrganizationRows.Members),
                ChartSections.Right(4, 1, OrganizationRows.Founding),
                ChartSections.Right(4, 2, SpyRows.Add),
                Levers(4, 3, "climate:carbon_tax"),
            };

        private static SectionEntry Levers(int screen, int tab, params string[] targets) =>
            ChartSections.Right(screen, tab, (column, context) => LeverColumns.Rows(column, context, targets));

        private static void DebtColumn(RectTransform column, SectionContext context)
        {
            if (context.Country == context.Player)
            {
                LeverColumns.Reserves(column, context);
                CrisisRows.Add(column, context);
            }
        }

        private static void ResearchColumn(RectTransform column, SectionContext context)
        {
            if (context.Country == context.Player)
            {
                if (context.Sim.Tech != null)
                {
                    TechRows.Add(column, context);
                }
                else
                {
                    DirectionRows.Add(column, context);
                }

                LeverColumns.Rows(column, context, "research:budget");
            }
        }
    }
}
