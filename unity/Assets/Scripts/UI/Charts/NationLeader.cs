using UnityEngine;

namespace GS.Unity.UI
{
    internal static class NationLeader
    {
        public static void Build(RectTransform column, SectionContext context)
        {
            var actors = context.Snapshot?.Actors;
            if (actors == null)
            {
                return;
            }

            SectionKit.Heading(column, "Pemimpin");
            InfoRows.Add(column, "Pemimpin ke", actors.LeaderNumber.ToString());
            InfoRows.Add(
                column,
                "Watak",
                string.Join(", ", System.Linq.Enumerable.Select(actors.Traits, ChartData.Name))
            );
            SectionKit.Heading(column, "Agenda");
            InfoRows.Add(column, "Sasaran", ChartData.Name(actors.AgendaId));
            InfoRows.Add(column, "Modal politik", ChartFormat.Value(ChartUnit.Number, actors.Capital));
        }
    }
}
