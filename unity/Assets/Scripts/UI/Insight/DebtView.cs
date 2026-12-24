using GS.Economy;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class DebtView : IInsightView
    {
        private readonly FactBoxes _facts;

        public DebtView(RectTransform column, SectionContext context)
        {
            _facts = new FactBoxes(column, "Suku bunga", "Bunga setahun", "Tunggakan");
        }

        public void Show(NationCard card)
        {
            FinanceReading finance = card.Finance;
            bool isLate = finance.Unpaid > 0.0;
            bool isDefault = finance.WrittenOff > 0.0;
            string part = finance.Revenue > 0.0
                ? ChartFormat.Value(ChartUnit.Percent, finance.Interest / finance.Revenue)
                : "0%";
            string mood = finance.IsInCrisis ? "sedang krisis" : "keadaan normal";
            Color rate = finance.IsInCrisis ? UiPalette.Bad : UiPalette.Text;
            _facts.Show(0, (ChartFormat.Value(ChartUnit.Percent, finance.InterestRate), mood), rate);
            _facts.Show(1, MoneyText.Short(finance.Interest * card.DollarScale), part + " pendapatan");
            string note = isDefault ? "sebagian dihapus" : isLate ? "belum dibayar" : "semua lunas";
            string late = MoneyText.Short(finance.Unpaid * card.DollarScale);
            _facts.Show(2, (late, note), isLate ? UiPalette.Bad : UiPalette.Text);
        }
    }
}
