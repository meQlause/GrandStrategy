using System;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class KenapaRowView
    {
        public static void Build(
            Transform parent,
            CauseRow row,
            HudIndicatorDef def,
            float scale,
            bool isSelected,
            Action<bool> onPress
        )
        {
            HudStyle style = HudStyle.Current;
            HudSizes sizes = style.sizes;
            string fill = isSelected ? style.colors.paperSelected : style.colors.paper;
            RectTransform block = HudUi.Block(parent, "Row", fill, isSelected ? style.colors.ink : null);
            HudUi.Size(block.gameObject, 0f, sizes.rowHeight, 1f);
            block
                .gameObject.AddComponent<LongPressButton>()
                .Bind(() => onPress(false), () => onPress(true), sizes.longPressSeconds);
            Color tone = HudNumbers.Tone(row.Impact, false);

            Text label = HudUi.Txt(
                block,
                row.Label + (row.CanDrill ? "  ›" : string.Empty),
                sizes.bodyFont - 2,
                style.colors.text
            );
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            HudUi.Anchor(label.rectTransform, 0.02f, 0f, 0.42f, 1f);
            BuildBar(block, row.Impact, scale, tone);
            Text value = HudUi.Txt(
                block,
                HudNumbers.Delta(def.format, row.Impact),
                sizes.bodyFont,
                style.colors.text,
                true
            );
            value.alignment = TextAnchor.MiddleRight;
            value.color = tone;
            HudUi.Anchor(value.rectTransform, 0.78f, 0f, 0.98f, 1f);
        }

        private static void BuildBar(Transform block, double impact, float scale, Color tone)
        {
            RectTransform area = UiFactory.Panel(block, "Bar", new Color(0f, 0f, 0f, 0f));
            HudUi.Anchor(area, 0.43f, 0.3f, 0.77f, 0.7f);
            RectTransform axis = UiFactory.Panel(area, "Axis", HudUi.Col(HudStyle.Current.colors.line));
            axis.anchorMin = new Vector2(0.5f, 0f);
            axis.anchorMax = new Vector2(0.5f, 1f);
            axis.sizeDelta = new Vector2(2f, 0f);
            float share = scale > 0f ? Mathf.Clamp01(Mathf.Abs((float)impact) / scale) * 0.5f : 0f;
            RectTransform fill = UiFactory.Panel(area, "Fill", tone);
            fill.anchorMin = new Vector2(impact >= 0.0 ? 0.5f : 0.5f - share, 0.1f);
            fill.anchorMax = new Vector2(impact >= 0.0 ? 0.5f + share : 0.5f, 0.9f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
        }
    }
}
