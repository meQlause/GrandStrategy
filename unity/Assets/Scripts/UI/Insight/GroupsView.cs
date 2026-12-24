using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class GroupsView : IInsightView
    {
        private readonly InsightTable _table;

        public GroupsView(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Siapa saja warganya");
            _table = new InsightTable(column, "Kelompok", ("Jumlah", 0.32f), ("Pengaruh", 0.55f), ("Puas", 0.78f));
        }

        public void Show(NationCard card) =>
            _table.Show(card.Groups.OrderByDescending(group => group.Size).Select(Line).ToList());

        private static TableLine Line(GroupCard group) =>
            new TableLine(
                InsightRules.NameOf(group.GroupId),
                TableCell.Percent(group.Size),
                TableCell.Percent(group.Power),
                Mood(group)
            )
            {
                Icon = InsightRules.IconOf(group.GroupId),
            };

        private static TableCell Mood(GroupCard group)
        {
            bool isUnhappy = group.Satisfaction < InsightRules.Current.unhappyBelow;
            string text = ChartFormat.Value(ChartUnit.Percent, group.Satisfaction);
            return new TableCell(text, null, isUnhappy ? UiPalette.Bad : UiPalette.Good);
        }
    }
}
