using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class OccupationCard
    {
        private readonly SectionContext _context;
        private readonly GameObject _root;
        private readonly Text _title;
        private readonly FactBoxes _facts;
        private readonly MeterRow _unrest;

        public OccupationCard(RectTransform column, SectionContext context)
        {
            _context = context;
            RectTransform body = UiFactory.Panel(column, "Occupation", Color.clear);
            body.GetComponent<Image>().raycastTarget = false;
            HudUi.Column(body.gameObject, UiMetrics.Units(2f), 0);
            _root = body.gameObject;
            _title = SectionKit.Write(SectionKit.Block(body, "Title", 24f), string.Empty, 13f);
            _title.font = UiFactory.FontOf(UiFontRole.Label);
            _facts = new FactBoxes(body, "Setoran", "Biaya", "Bersih");
            _unrest = new MeterRow(body, "peringatan", "Perlawanan");
        }

        public void Show(OccupationReading item, NationCard card)
        {
            _root.SetActive(item != null);
            if (item == null)
            {
                return;
            }

            bool isOurs = item.OccupierId == card.CountryId;
            string names = $"{_context.NameOf(item.OccupierId)} menduduki {_context.NameOf(item.OccupiedId)}";
            _title.text = $"{names}, {item.StartYear} sampai {item.EndYear}";
            double tribute = item.YearlyTribute * card.DollarScale;
            double cost = item.YearlyCost * card.DollarScale;
            double net = isOurs ? tribute - cost : -tribute;
            _facts.Show(0, MoneyText.Short(tribute), isOurs ? "masuk setahun" : "keluar setahun");
            _facts.Show(1, MoneyText.Short(cost), isOurs ? "keluar setahun" : "biaya mereka");
            _facts.Show(2, (MoneyText.Change(net), "setahun"), HudNumbers.Tone(net, false));
            bool isHot = item.Resistance >= InsightRules.Current.hotResistance;
            string value = ChartFormat.Value(ChartUnit.Percent, item.Resistance);
            Color tone = isHot ? UiPalette.Bad : ChartColors.Pick(1);
            _unrest.Show(item.Resistance, (value, isHot ? "Membara" : "Ada"), tone);
        }
    }
}
