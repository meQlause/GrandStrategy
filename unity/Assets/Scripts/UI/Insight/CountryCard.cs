using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class CountryCard
    {
        public static void Add(RectTransform column, SectionContext context)
        {
            NationCard card = context.Session.Insight.Nation(context.Country);
            if (card == null)
            {
                return;
            }

            new ProgressHero(column).Show(ProgressScale.Of(context.Session.Insight, context.Country));
            var facts = new FactBoxes(column, "Penduduk", "Per orang", "Biaya hidup");
            double people = card.People * InsightRules.Current.peoplePerWorker;
            double output = context.Sim.Dollars.Yearly(context.Country);
            facts.Show(0, InsightRules.People(card.People), "orang");
            facts.Show(1, MoneyText.Short(people > 0.0 ? output / people : 0.0), "setahun");
            facts.Show(2, ChartFormat.Value(ChartUnit.Percent, card.Finance.CostOfLiving), "dari pendapatan");
            new ProvincesView(column, context).Show(card);
        }
    }
}
