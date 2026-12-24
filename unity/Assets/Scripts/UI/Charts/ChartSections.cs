using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class ChartSections
    {
        public static IReadOnlyList<SectionEntry> All { get; } =
            NationCharts
                .All.Concat(EconomyCharts.All)
                .Concat(MilitaryCharts.All)
                .Concat(ResearchCharts.All)
                .Concat(WorldCharts.All)
                .ToList();

        public static SectionEntry Left(int screen, int tab, Action<RectTransform, SectionContext> build) =>
            new SectionEntry(new SectionSlot(screen, tab, ColumnSide.Left), build);

        public static SectionEntry Right(int screen, int tab, Action<RectTransform, SectionContext> build) =>
            new SectionEntry(new SectionSlot(screen, tab, ColumnSide.Right), build);
    }
}
