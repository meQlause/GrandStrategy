using System.Collections.Generic;
using System.Linq;

namespace GS.Unity.UI
{
    internal static class SectionCatalog
    {
        private static readonly IReadOnlyList<SectionEntry> All = ChartSections
            .All.Concat(LeverSections.All)
            .Concat(InsightSections.All)
            .ToList();

        public static IReadOnlyList<SectionEntry> For(SectionSlot column) =>
            All.Where(entry => entry.Slot.SharesColumn(column)).OrderBy(entry => entry.Slot.Order).ToList();
    }
}
