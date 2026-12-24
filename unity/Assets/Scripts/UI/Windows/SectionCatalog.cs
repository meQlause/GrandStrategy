using System.Linq;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class SectionCatalog
    {
        public static void Build(SectionSlot column, RectTransform parent, SectionContext context)
        {
            var entries = ChartSections
                .All.Concat(LeverSections.All)
                .Where(entry => entry.Slot.SharesColumn(column))
                .OrderBy(entry => entry.Slot.Order);
            foreach (SectionEntry entry in entries)
            {
                entry.Build(parent, context);
            }
        }
    }
}
