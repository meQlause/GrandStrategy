using GS.Economy;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class StimulusView : IInsightView
    {
        public const string Key = "subsidy:pangan";

        private readonly FactBoxes _state;
        private readonly FactBoxes _people;

        public StimulusView(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Uang negara");
            _state = new FactBoxes(column, "Pendapatan", "Saldo", "Utang");
            SectionKit.Heading(column, "Yang dirasakan warga");
            _people = new FactBoxes(column, "Biaya hidup", "Inflasi", "Pengangguran");
        }

        public void Show(NationCard card)
        {
            FinanceReading finance = card.Finance;
            double balance = -finance.Deficit * card.DollarScale;
            _state.Show(0, MoneyText.Short(finance.Revenue * card.DollarScale), "setahun");
            _state.Show(1, (MoneyText.Change(balance), "setahun"), HudNumbers.Tone(balance, false));
            _state.Show(2, ChartFormat.Value(ChartUnit.Percent, finance.DebtToOutput), "dari output");
            _people.Show(0, ChartFormat.Value(ChartUnit.Percent, finance.CostOfLiving), "dari pendapatan");
            bool isFast = finance.Inflation > InsightRules.Current.fastInflation;
            string pace = ChartFormat.Value(ChartUnit.Percent, finance.Inflation);
            _people.Show(1, (pace, "setahun"), isFast ? UiPalette.Bad : UiPalette.Text);
            _people.Show(2, ChartFormat.Value(ChartUnit.Percent, card.Unemployment), "dari pekerja");
        }

        public static void Levers(RectTransform column, SectionContext context)
        {
            if (context.Country != context.Player)
            {
                SectionKit.Note(column, "Tuas hanya untuk negaramu sendiri.");
                return;
            }

            foreach (LeverBundle bundle in InsightRules.Current.stimulusGroups)
            {
                string[] known = System.Array.FindAll(bundle.targets, item => context.Draft.TryRange(item, out _));
                if (known.Length > 0)
                {
                    SectionKit.Heading(column, bundle.name);
                }

                foreach (string target in known)
                {
                    NotchRow.Add(column, context, target);
                }
            }

            if (UiMetrics.IsWide && context.Draft.Opened.Length > 0)
            {
                ImpactTable.Add(column, context, context.Draft.Opened);
            }
        }

        public static void Trends(RectTransform column, SectionContext context)
        {
            var spec = new ChartSpec("Saldo anggaran", ChartUnit.Dollar);
            LineChart.Add(column, spec, new[] { ChartData.Series(context, ChartKeys.Deficit, "Saldo").Times(-1.0) });
            var living = ChartData.Series(context, ChartKeys.Living, "Standar hidup");
            LineChart.Add(column, new ChartSpec("Standar hidup", ChartUnit.Percent), new[] { living });
        }
    }
}
