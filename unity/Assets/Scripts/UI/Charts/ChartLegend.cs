using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class ChartLegend
    {
        private const float Swatch = 10f;

        public static void Build(RectTransform strip, IReadOnlyList<ChartSeries> series)
        {
            HudUi.Row(strip.gameObject, UiMetrics.Units(5f), 0).childForceExpandHeight = false;
            for (int index = 0; index < series.Count; index++)
            {
                RectTransform mark = UiFactory.Panel(strip, "Swatch", Color.white);
                mark.GetComponent<Image>().color = ChartColors.Pick(index);
                HudUi.Size(mark.gameObject, UiMetrics.Units(Swatch), UiMetrics.Units(Swatch));
                Text label = UiFactory.Label(strip, "Name", series[index].Label, UiMetrics.Font(12f));
                label.color = UiPalette.Muted;
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                label.verticalOverflow = VerticalWrapMode.Overflow;
                float width = label.preferredWidth + UiMetrics.Units(6f);
                HudUi.Size(label.gameObject, width, UiMetrics.Units(16f));
            }
        }
    }
}
