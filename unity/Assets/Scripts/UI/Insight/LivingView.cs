using GS.Economy;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class LivingView : IInsightView
    {
        private readonly FactBoxes _prices;
        private readonly MeterRow _gap;
        private readonly MeterRow _mix;

        public LivingView(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Harga dan biaya hidup");
            _prices = new FactBoxes(column, "Biaya hidup", "Tingkat harga", "Inflasi");
            _gap = new MeterRow(column, "stabilitas", "Ketimpangan");
            _mix = new MeterRow(column, "dunia", "Keragaman");
        }

        public void Show(NationCard card)
        {
            FinanceReading finance = card.Finance;
            _prices.Show(0, ChartFormat.Value(ChartUnit.Percent, finance.CostOfLiving), "dari pendapatan");
            _prices.Show(1, (finance.PriceLevel * 100.0).ToString("0", ChartFormat.Culture), "tahun 2000 = 100");
            Color tone = finance.Inflation > InsightRules.Current.fastInflation ? UiPalette.Bad : UiPalette.Text;
            _prices.Show(2, (ChartFormat.Value(ChartUnit.Percent, finance.Inflation), "setahun"), tone);
            _gap.Show(card.Provinces.Inequality, "antar provinsi");
            _mix.Show(card.Identity.Diversity, "asal dan agama");
        }
    }
}
