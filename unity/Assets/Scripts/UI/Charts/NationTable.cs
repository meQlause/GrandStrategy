using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class NationTable
    {
        private const float HeadHeight = 24f;
        private const float RowHeight = 42f;
        private const float NameShare = 0.3f;

        private readonly SectionContext _context;
        private readonly IReadOnlyList<NationColumn> _columns;
        private readonly Dictionary<NationColumn, double> _peaks;
        private int _sorted = -1;

        private NationTable(SectionContext context, IReadOnlyList<NationColumn> columns, IReadOnlyList<string> rows)
        {
            _context = context;
            _columns = columns;
            Rows = rows.ToList();
            _peaks = columns.ToDictionary(column => column, column => Peak(column, rows));
        }

        private List<string> Rows { get; set; }

        public Action<string> Picked { get; set; }

        public string Chosen { get; set; }

        public static NationTable Create(
            SectionContext context,
            IReadOnlyList<NationColumn> columns,
            IReadOnlyList<string> rows
        ) => new NationTable(context, columns, rows);

        public void Build(RectTransform column)
        {
            float height = HeadHeight + Rows.Count * RowHeight;
            Draw(SectionKit.Block(column, "Table", height));
        }

        private static double Peak(NationColumn column, IReadOnlyList<string> rows) =>
            rows.Count == 0 ? 1.0 : Math.Max(rows.Max(id => Math.Abs(column.Read(id))), 1e-9);

        private void Draw(RectTransform block)
        {
            HudUi.Clear(block);
            Header(block);
            for (int index = 0; index < Rows.Count; index++)
            {
                Row(block, index, Rows[index]);
            }
        }

        private void Header(RectTransform block)
        {
            var top = new Vector4(0f, 1f, NameShare, 1f);
            var box = new Vector4(4f, -HeadHeight, 0f, 0f);
            SectionKit.Write(SectionKit.Area(block, "Head", top, box), "Negara", 12f).color = UiPalette.Muted;
            for (int index = 0; index < _columns.Count; index++)
            {
                HeaderCell(block, index);
            }
        }

        private void HeaderCell(RectTransform block, int index)
        {
            float width = (1f - NameShare) / _columns.Count;
            var anchors = new Vector4(NameShare + index * width, 1f, NameShare + (index + 1) * width, 1f);
            RectTransform area = SectionKit.Area(block, "Sort", anchors, new Vector4(4f, -HeadHeight, 0f, 0f));
            area.GetComponent<Image>().raycastTarget = true;
            HudUi.Tap(area).onClick.AddListener(() => Sort(block, index));
            string mark = _sorted == index ? " •" : string.Empty;
            Text title = SectionKit.Write(area, _columns[index].Title + mark, 12f);
            title.color = _sorted == index ? UiPalette.BronzeLight : UiPalette.Muted;
        }

        private void Sort(RectTransform block, int index)
        {
            _sorted = index;
            NationColumn column = _columns[index];
            bool isRank = column.Unit == ChartUnit.Rank;
            Rows = isRank ? Rows.OrderBy(column.Read).ToList() : Rows.OrderByDescending(column.Read).ToList();
            Draw(block);
        }

        private void Row(RectTransform block, int index, string id)
        {
            var top = new Vector4(0f, 1f, 1f, 1f);
            float upper = -HeadHeight - index * RowHeight;
            bool isChosen = id == Chosen;
            RectTransform row = UiFactory.Panel(block, "Nation_" + id, isChosen ? UiPalette.Selected : Color.clear);
            UiPlace.Set(row, top, new Vector4(0f, upper - RowHeight, 0f, upper));
            SectionKit.Divider(row);
            if (Picked != null)
            {
                HudUi.Tap(row).onClick.AddListener(() => Picked(id));
            }

            Identity(row, id);
            for (int column = 0; column < _columns.Count; column++)
            {
                float width = (1f - NameShare) / _columns.Count;
                var anchors = new Vector4(NameShare + column * width, 0f, NameShare + (column + 1) * width, 1f);
                RectTransform area = SectionKit.Area(row, "Cell", anchors, new Vector4(4f, 0f, -2f, 0f));
                Cell(area, _columns[column], id);
            }
        }

        private void Cell(RectTransform area, NationColumn column, string id)
        {
            if (column.Cell == NationCell.Trend)
            {
                NationCells.Spark(area, _context, id, ChartKeys.Output);
                return;
            }

            NationCells.Fill(area, column, id, _peaks[column]);
        }

        private void Identity(RectTransform row, string id)
        {
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            RectTransform chip = UiFactory.Panel(row, "Flag", Color.white);
            chip.GetComponent<Image>().color = _context.Map.Colors.Of(id);
            UiPlace.Set(chip, left, new Vector4(4f, -10f, 34f, 10f));
            RectTransform code = SectionKit.Area(chip, "Code", new Vector4(0f, 0f, 1f, 1f), Vector4.zero);
            Text letters = SectionKit.Write(code, id.ToUpperInvariant(), 12f, TextAnchor.MiddleCenter);
            letters.font = UiFactory.FontOf(UiFontRole.Strong);
            var across = new Vector4(0f, 0f, NameShare, 1f);
            RectTransform area = SectionKit.Area(row, "Name", across, new Vector4(40f, 0f, 0f, 0f));
            Text name = SectionKit.Write(area, _context.NameOf(id), 13f);
            name.verticalOverflow = VerticalWrapMode.Truncate;
            name.color = id == _context.Player ? UiPalette.BronzeLight : UiPalette.Text;
        }
    }
}
