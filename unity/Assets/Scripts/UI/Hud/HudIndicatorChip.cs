using System;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudIndicatorChip
    {
        private readonly HudIndicatorDef _def;
        private readonly Image _background;
        private readonly Text _delta;
        private readonly Text _value;
        private readonly Image _arrow;
        private readonly SparklineGraphic _spark;

        public HudIndicatorChip(Transform bar, HudIndicatorDef def, Action onTap, Action onHold)
        {
            HudStyle style = HudStyle.Current;
            HudSizes sizes = style.sizes;
            _def = def;
            RectTransform block = HudUi.Block(bar, "Ind_" + def.id, style.colors.well);
            _background = block.GetComponent<Image>();
            HudUi.Size(block.gameObject, sizes.chipMinWidth, 0f, 1f).minWidth = sizes.chipMinWidth;
            block.gameObject.AddComponent<LongPressButton>().Bind(onTap, onHold, sizes.longPressSeconds);
            UiTouchSettings.Current.Widen(_background);

            Text label = HudUi.Txt(block, def.label.ToUpperInvariant(), sizes.labelFont, style.colors.muted);
            HudUi.Anchor(label.rectTransform, 0.05f, 0.58f, 0.62f, 0.98f);
            _delta = HudUi.Txt(block, string.Empty, sizes.deltaFont, style.colors.muted, true);
            _delta.alignment = TextAnchor.MiddleRight;
            HudUi.Anchor(_delta.rectTransform, 0.45f, 0.58f, 0.96f, 0.98f);
            _arrow = UiFactory.Panel(block, "Arrow", Color.white).GetComponent<Image>();
            _arrow.raycastTarget = false;
            _arrow.preserveAspect = true;
            HudUi.Anchor(_arrow.rectTransform, 0.6f, 0.66f, 0.7f, 0.9f);
            _value = HudUi.Txt(block, "-", sizes.valueFont, style.colors.text, true);
            HudUi.Anchor(_value.rectTransform, 0.05f, 0.02f, 0.62f, 0.6f);
            _spark = new GameObject(
                "Spark",
                typeof(RectTransform),
                typeof(SparklineGraphic)
            ).GetComponent<SparklineGraphic>();
            _spark.transform.SetParent(block, false);
            _spark.raycastTarget = false;
            HudUi.Anchor(_spark.rectTransform, 0.6f, 0.06f, 0.96f, 0.56f);
        }

        public void SetSelected(bool isSelected)
        {
            UiSkin.Sliced(_background, isSelected ? "ceruk_pilih" : "ceruk");
        }

        public void Show(HudReadings readings)
        {
            HudStyle style = HudStyle.Current;
            HudTrend trend = readings.Trend(_def);
            Color tone = HudNumbers.Tone(trend.Delta, _def.inverse);
            _value.text = HudNumbers.Value(_def.format, readings.Value(_def));
            _delta.text = HudNumbers.Delta(_def.format, trend.Delta);
            _delta.color = tone;
            HudNumbers.ShowArrow(_arrow, trend.Delta, tone);
            double[] samples = new double[trend.Samples.Count];
            for (int index = 0; index < samples.Length; index++)
            {
                samples[index] = trend.Samples[index];
            }

            _spark.SetValues(samples, style.sizes.sparkLine, tone);
        }

        public string Summary(HudReadings readings)
        {
            HudTrend trend = readings.Trend(_def);
            string months = HudStyle.Current.format.trendMonths.ToString();
            string value = HudNumbers.Value(_def.format, readings.Value(_def));
            string delta = HudNumbers.Delta(_def.format, trend.Delta);
            return string.Format(HudStyle.Current.texts.summary, _def.label, value, delta, months);
        }
    }
}
