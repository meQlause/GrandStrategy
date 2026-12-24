using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class CollapseView : IInsightView
    {
        private const double HoldSpan = 2.0;

        private readonly SectionContext _context;
        private readonly GameObject _root;
        private readonly Text _title;
        private readonly Text _line;
        private readonly Text _wayOut;
        private readonly CollapseSteps _steps;
        private readonly MeterRow _arrears;
        private readonly MeterRow _calm;
        private readonly MeterRow _hold;

        public CollapseView(RectTransform column, SectionContext context)
        {
            _context = context;
            RectTransform body = UiFactory.Panel(column, "Collapse", Color.clear);
            body.GetComponent<Image>().raycastTarget = false;
            HudUi.Column(body.gameObject, UiMetrics.Units(4f), 0);
            _root = body.gameObject;
            (_title, _line) = Banner(body);
            _steps = new CollapseSteps(body);
            _arrears = new MeterRow(body, "anggaran", "Tunggakan");
            _calm = new MeterRow(body, "stabilitas", "Stabilitas");
            _hold = new MeterRow(body, "pertahanan", "Pasukan penahan");
            _wayOut = SectionKit.Note(body, string.Empty);
            _wayOut.color = UiPalette.BronzeLight;
        }

        public void Show(NationCard card)
        {
            CollapseReading reading = _context.Session.Insight.Collapse(card.CountryId);
            bool isShown = reading != null && reading.Stage != CollapseStage.Calm;
            _root.SetActive(isShown);
            if (!isShown)
            {
                return;
            }

            _title.text = CollapseText.Title(reading);
            _line.text = CollapseText.Line(reading);
            _wayOut.text = CollapseText.WayOut(reading);
            _wayOut.transform.parent.gameObject.SetActive(_wayOut.text.Length > 0);
            _steps.Show((int)reading.Stage);
            Check(_arrears, reading.Arrears, reading.Arrears > 0.0 ? "Menumpuk" : string.Empty);
            bool isLow = reading.Stability < reading.StabilityLimit;
            Check(_calm, reading.Stability, isLow ? "Terlalu rendah" : string.Empty);
            _calm.Mark(reading.StabilityLimit);
            Check(_hold, reading.Hold, reading.Hold < 1.0 ? "Kurang" : string.Empty, HoldSpan);
            _hold.Mark(1.0 / HoldSpan);
        }

        private static void Check(MeterRow row, double level, string trouble, double span = 1.0)
        {
            bool isBad = trouble.Length > 0;
            string value = ChartFormat.Value(ChartUnit.Percent, level);
            row.Show(level / span, (value, isBad ? trouble : "Aman"), isBad ? UiPalette.Bad : UiPalette.Good);
        }

        private static (Text Title, Text Line) Banner(RectTransform body)
        {
            RectTransform block = SectionKit.Block(body, "Banner", 66f);
            RectTransform well = SectionKit.Well(block, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, 4f, 0f, 0f));
            UiFrame.AddRule(well, new Vector4(0f, 0f, 0f, 1f), new Vector4(0f, 0f, 3f, 0f), UiPalette.Bad);
            Image icon = LeverArt.Icon(well, "peringatan", UiPalette.Bad);
            UiPlace.Set(icon.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(14f, -14f, 42f, 14f));
            Text title = LeverArt.Write(well, string.Empty, 17f, new Vector4(54f, 28f, -10f, -6f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            title.color = UiPalette.Bad;
            Text line = LeverArt.Write(well, string.Empty, 12.5f, new Vector4(54f, 6f, -10f, -34f));
            line.resizeTextMaxSize = line.fontSize;
            line.resizeTextMinSize = UiMetrics.Font(12f) - 3;
            line.resizeTextForBestFit = true;
            return (title, line);
        }
    }
}
