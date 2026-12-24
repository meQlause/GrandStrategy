using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class GrowthRow
    {
        public const string Topic = "pertumbuhan";

        public static void Add(RectTransform column, SectionContext context)
        {
            if (!context.Sim.Dollars.IsActive)
            {
                return;
            }

            SectionKit.Note(column, MoneyText.Basis);
            if (context.OpenGrowth == null || context.Country != context.Player)
            {
                return;
            }

            string title = IsKnown(context) ? "Pertumbuhan " + Rate(context) : "Pertumbuhan";
            Button why = UiFactory.ActionButton(
                column,
                "Growth",
                title + " · Kenapa?",
                context.OpenGrowth,
                null,
                null,
                UiMetrics.Font(13.5f)
            );
            HudUi.Size(why.gameObject, -1f, UiMetrics.Units(36f));
        }

        public static bool IsKnown(SectionContext context) =>
            context.Sim.Dollars.Growth(context.Player).Factors.Count > 0;

        public static string Rate(SectionContext context)
        {
            double rate = context.Sim.Dollars.Growth(context.Player).Rate;
            return ChartFormat.Signed(ChartUnit.Percent, rate) + "%/tahun";
        }
    }
}
