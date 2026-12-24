using System;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudIndicatorChip
    {
        private const int Diamonds = 4;

        private readonly HudIndicatorDef _def;
        private readonly Image _background;
        private readonly Text _value;
        private readonly Text _delta;
        private readonly Image _arrow;
        private readonly Image[] _stones;
        private readonly SparklineGraphic _spark;

        public HudIndicatorChip(Transform bar, HudIndicatorDef def, Action onTap, Action onHold)
        {
            _def = def;
            RectTransform block = UiFactory.Panel(bar, "Ind_" + def.id, Color.white);
            _background = block.GetComponent<Image>();
            SetSelected(false);
            block
                .gameObject.AddComponent<LongPressButton>()
                .Bind(onTap, onHold, HudStyle.Current.sizes.longPressSeconds);
            Image icon = LeverArt.Icon(block, def.id, UiPalette.Bronze);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(icon.rectTransform, left, new Vector4(6f, -9f, 22f, 9f));
            Text label = Line(block, 11f, new Vector4(27f, 21f, 0f, -3f));
            label.text = def.label;
            label.color = UiPalette.Muted;
            _value = Line(block, 14.5f, new Vector4(27f, 4f, 0f, -22f));
            _value.font = UiFactory.FontOf(UiFontRole.Strong);
            if (def.id == "modal_politik")
            {
                _stones = Enumerable.Range(0, Diamonds).Select(index => Stone(block, index)).ToArray();
                _value.alignment = TextAnchor.MiddleRight;
                UiPlace.Set(_value.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, 0f, -6f, 0f));
                return;
            }

            _delta = Line(block, 11.5f, new Vector4(70f, 4f, 0f, -22f));
            _delta.font = UiFactory.FontOf(UiFontRole.Strong);
            _arrow = LeverArt.Piece(block, "panah_naik");
            if (UiMetrics.IsWide)
            {
                _spark = Spark(block);
            }
        }

        public void SetSelected(bool isSelected)
        {
            UiSkin.Sliced(_background, isSelected ? "ceruk_pilih" : "ceruk");
        }

        public void Show(HudReadings readings)
        {
            double value = readings.Value(_def);
            _value.text = HudNumbers.Value(_def.format, value);
            if (_stones != null)
            {
                for (int index = 0; index < _stones.Length; index++)
                {
                    UiSkin.Simple(_stones[index], value >= index + 0.5 ? "permata_isi" : "permata_kosong");
                }

                return;
            }

            ShowChange(readings.Trend(_def));
        }

        public string Summary(HudReadings readings)
        {
            HudTrend trend = readings.Trend(_def);
            string months = HudStyle.Current.format.trendMonths.ToString();
            string value = HudNumbers.Value(_def.format, readings.Value(_def));
            string delta = HudNumbers.Delta(_def.format, trend.Delta);
            return string.Format(HudStyle.Current.texts.summary, _def.label, value, delta, months);
        }

        private void ShowChange(HudTrend trend)
        {
            Color tone = HudNumbers.Tone(trend.Delta, _def.inverse);
            bool isFlat = Math.Abs(trend.Delta) < HudStyle.Current.format.zeroEpsilon;
            _arrow.enabled = !isFlat;
            _delta.enabled = !isFlat;
            _delta.text = HudNumbers.Delta(_def.format, trend.Delta).TrimStart('+', '-', '−');
            _delta.color = tone;
            float offset = 31f + (_value.preferredWidth / UiMetrics.Scale);
            UiSkin.Simple(_arrow, trend.Delta > 0.0 ? "panah_naik" : "panah_turun");
            _arrow.color = tone;
            var corner = new Vector4(0f, 0f, 0f, 0f);
            UiPlace.Set(_arrow.rectTransform, corner, new Vector4(offset, 9f, offset + 7f, 16f));
            UiPlace.Set(_delta.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(offset + 9f, 4f, 0f, -22f));
            if (_spark != null)
            {
                double[] samples = trend.Samples.ToArray();
                _spark.SetValues(samples, HudStyle.Current.sizes.sparkLine, tone);
            }
        }

        private static SparklineGraphic Spark(Transform block)
        {
            var spark = new GameObject("Spark", typeof(RectTransform), typeof(SparklineGraphic));
            spark.transform.SetParent(block, false);
            var right = new Vector4(1f, 0f, 1f, 1f);
            UiPlace.Set((RectTransform)spark.transform, right, new Vector4(-62f, 14f, -10f, -14f));
            var line = spark.GetComponent<SparklineGraphic>();
            line.raycastTarget = false;
            return line;
        }

        private static Image Stone(Transform block, int index)
        {
            Image stone = LeverArt.Piece(block, "permata_kosong");
            float left = 27f + (index * 10f);
            UiPlace.Set(stone.rectTransform, Vector4.zero, new Vector4(left, 8f, left + 10f, 18f));
            return stone;
        }

        private static Text Line(Transform block, float size, Vector4 box)
        {
            Text text = UiFactory.Label(block, "Line", string.Empty, UiMetrics.Font(size));
            UiPlace.Set(text.rectTransform, new Vector4(0f, 0f, 1f, 1f), box);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }
    }
}
