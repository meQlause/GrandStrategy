using System.Collections.Generic;
using System.Linq;
using System.Text;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class KenapaPanel
    {
        private readonly HudReadings _readings;
        private readonly QuickSummary _summary;
        private readonly System.Action _onClosed;
        private GameObject _root;
        private Text _title;
        private Text _delta;
        private Image _arrow;
        private SparklineGraphic _spark;
        private RectTransform _rows;
        private LeverTrialView _lever;
        private HudIndicatorDef _def;
        private CauseRow _picked;

        public KenapaPanel(HudReadings readings, QuickSummary summary, System.Action onClosed)
        {
            _readings = readings;
            _summary = summary;
            _onClosed = onClosed;
        }

        public bool IsOpen => _root != null && _root.activeSelf;

        public HudIndicatorDef Current => _def;

        public void Build(Transform parent)
        {
            HudStyle style = HudStyle.Current;
            RectTransform panel = UiFactory.BorderedPanel(parent, "KenapaPanel", UiPalette.Panel);
            HudUi.Anchor(panel, style.sizes.panelMinX, style.sizes.panelMinY, 0.996f, style.sizes.panelMaxY);
            HudUi.Column(panel.gameObject, 10f, 20);
            BuildHeader(panel);
            _spark = new GameObject(
                "BigSpark",
                typeof(RectTransform),
                typeof(SparklineGraphic)
            ).GetComponent<SparklineGraphic>();
            _spark.transform.SetParent(panel, false);
            HudUi.Size(_spark.gameObject, 0f, style.sizes.bigSparkHeight, 1f);
            Text section = HudUi.Txt(panel, style.texts.parts, style.sizes.labelFont, style.colors.muted);
            HudUi.Size(section.gameObject, 0f, style.sizes.labelFont + 10f, 1f);
            RectTransform content = UiFactory.ScrollBox(
                panel,
                "Scroll",
                new Color(0f, 0f, 0f, 0f),
                out ScrollRect scroll
            );
            HudUi.Size(scroll.gameObject, 0f, 0f, 1f).flexibleHeight = 1f;
            _rows = content;
            _lever = new LeverTrialView(panel, _readings, () => Show(_def));
            _root = panel.gameObject;
            _root.SetActive(false);
        }

        public void Show(HudIndicatorDef def)
        {
            _def = def;
            HudTrend trend = _readings.Trend(def);
            HudStyle style = HudStyle.Current;
            string value = HudNumbers.Value(def.format, _readings.Value(def));
            _title.text = string.Format(style.texts.why, def.label, value);
            Color tone = HudNumbers.Tone(trend.Delta, def.inverse);
            _delta.text =
                HudNumbers.Delta(def.format, trend.Delta)
                + " "
                + string.Format(style.texts.perMonths, style.format.trendMonths);
            _delta.color = tone;
            HudNumbers.ShowArrow(_arrow, trend.Delta, tone);
            _spark.SetValues(trend.Samples.ToArray(), style.sizes.sparkLine, tone);
            _root.SetActive(true);
            _picked = null;
            RebuildRows();
            _lever.Show(def);
        }

        public void Hide()
        {
            _root.SetActive(false);
            _onClosed();
        }

        private void BuildHeader(Transform panel)
        {
            HudStyle style = HudStyle.Current;
            RectTransform header = UiFactory.Panel(panel, "Header", new Color(0f, 0f, 0f, 0f));
            HudUi.Size(header.gameObject, 0f, style.sizes.titleFont + 22f, 1f);
            HudUi.Row(header.gameObject, 8f, 0);
            _title = HudUi.Txt(header, string.Empty, style.sizes.titleFont, style.colors.text, true);
            HudUi.Size(_title.gameObject, 0f, 0f, 1f);
            _arrow = UiFactory.Panel(header, "Arrow", Color.white).GetComponent<Image>();
            _arrow.preserveAspect = true;
            HudUi.Size(_arrow.gameObject, style.sizes.deltaFont, 0f);
            _delta = HudUi.Txt(header, string.Empty, style.sizes.deltaFont, style.colors.muted, true);
            _delta.alignment = TextAnchor.MiddleRight;
            HudUi.Size(_delta.gameObject, 190f, 0f);
            Button close = UiFactory.CloseButton(header, "Close", "X", Hide, null, style.Of(style.colors.turnText), 22);
            HudUi.Size(close.gameObject, 52f, 0f);
        }

        private void RebuildRows()
        {
            HudStyle style = HudStyle.Current;
            HudUi.Clear(_rows);
            IReadOnlyList<CauseRow> rows = _readings.Rows(_def);
            if (rows.Count == 0)
            {
                Text empty = HudUi.Txt(_rows, style.texts.noParts, style.sizes.bodyFont - 2, style.colors.muted);
                empty.horizontalOverflow = HorizontalWrapMode.Wrap;
                HudUi.Size(empty.gameObject, 0f, style.sizes.rowHeight * 1.5f, 1f);
            }

            float scale = rows.Count == 0 ? 0f : (float)rows.Max(row => System.Math.Abs(row.Impact));
            foreach (CauseRow row in rows)
            {
                CauseRow captured = row;
                bool isPicked = _picked != null && _picked.Label == row.Label;
                KenapaRowView.Build(_rows, row, _def, scale, isPicked, isHold => OnRow(captured, isHold));
            }

            BuildChain();
        }

        private void BuildChain()
        {
            HudStyle style = HudStyle.Current;
            if (_picked == null || !_picked.CanDrill)
            {
                return;
            }

            RectTransform box = HudUi.Block(_rows, "Chain", style.colors.well);
            string text = ChainText();
            Text body = HudUi.Txt(box, text, style.sizes.bodyFont - 2, style.colors.text);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Stretch(body.rectTransform, 10f, 6f);
            int lines = text.Split('\n').Length;
            HudUi.Size(box.gameObject, 0f, (lines + 1) * (style.sizes.bodyFont + 8f), 1f);
        }

        private string ChainText()
        {
            HudStyle style = HudStyle.Current;
            IReadOnlyList<CauseRow> chain = _readings.Chain(_picked);
            var text = new StringBuilder(style.texts.chain).AppendLine();
            for (int index = 0; index < chain.Count; index++)
            {
                CauseRow item = chain[index];
                string lead = index == 0 ? "•" : "← " + style.texts.because;
                string detail = item.Detail.Length > 0 ? " (" + item.Detail + ")" : string.Empty;
                text.AppendLine($"{lead} {item.Label} {HudNumbers.Delta(_def.format, item.Impact)}{detail}");
            }

            return text.ToString();
        }

        private void OnRow(CauseRow row, bool isHold)
        {
            if (isHold)
            {
                string detail = row.Detail.Length > 0 ? "\n" + row.Detail : string.Empty;
                _summary.Show($"{row.Label}: {HudNumbers.Delta(_def.format, row.Impact)}{detail}");
                return;
            }

            _picked = row;
            RebuildRows();
        }
    }
}
