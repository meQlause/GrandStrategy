using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class InsightSections
    {
        private const int Stimulus = ScreenCatalog.StimulusTab;

        public static IReadOnlyList<SectionEntry> All { get; } =
            new[]
            {
                Live(new SectionSlot(0, 0, ColumnSide.Left, -1), (column, use) => new GroupsView(column, use)),
                Live(new SectionSlot(0, 0, ColumnSide.Right, -1), (column, use) => new ProvincesView(column, use)),
                Live(new SectionSlot(0, 1, ColumnSide.Left, 1), (column, use) => new LivingView(column, use)),
                Live(new SectionSlot(0, 1, ColumnSide.Left, 2), (column, use) => new MigrationView(column, use)),
                Live(new SectionSlot(1, 1, ColumnSide.Left, -1), (column, use) => new DebtView(column, use)),
                Live(new SectionSlot(1, 1, ColumnSide.Right, -1), (column, use) => new CollapseView(column, use)),
                Live(new SectionSlot(2, 2, ColumnSide.Left, -1), (column, use) => new CollapseView(column, use)),
                Live(new SectionSlot(1, 1, ColumnSide.Right, 1), (column, use) => new ReservesView(column, use)),
                Live(new SectionSlot(1, Stimulus, ColumnSide.Left), (column, use) => new StimulusView(column, use)),
                new SectionEntry(new SectionSlot(1, Stimulus, ColumnSide.Left, 1), StimulusView.Trends),
                new SectionEntry(new SectionSlot(1, Stimulus, ColumnSide.Right), StimulusView.Levers),
                Live(new SectionSlot(2, 3, ColumnSide.Left, 1), (column, use) => new OccupationView(column, use)),
                Live(new SectionSlot(4, 0, ColumnSide.Right, 1), (column, use) => new ReputationView(column, use)),
                new SectionEntry(new SectionSlot(4, 4, ColumnSide.Right, 1), Legacy),
            };

        private static void Legacy(RectTransform column, SectionContext context)
        {
            var spec = new ActionSpec("peringkat", "Skor warisan", "Urutan semua negara sejak tahun 2000")
            {
                Run = () => context.OpenLegacy?.Invoke(),
            };
            ActionRow.Add(column, spec);
        }

        private static SectionEntry Live(
            SectionSlot slot,
            Func<RectTransform, SectionContext, IInsightView> open
        ) => new SectionEntry(slot, open);
    }
}
