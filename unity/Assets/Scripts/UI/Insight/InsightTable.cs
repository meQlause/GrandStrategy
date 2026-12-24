using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class InsightTable
    {
        private readonly RectTransform _body;
        private readonly GameObject _head;
        private readonly IReadOnlyList<(string Title, float From)> _columns;
        private readonly List<TableRow> _rows = new List<TableRow>();

        public InsightTable(RectTransform column, string head, params (string Title, float From)[] columns)
        {
            _columns = columns;
            RectTransform top = SectionKit.Block(column, "TableHead", 22f);
            _head = top.gameObject;
            SectionKit.Divider(top);
            Head(top, head, new Vector2(0f, columns[0].From), TextAnchor.MiddleLeft);
            for (int index = 0; index < columns.Length; index++)
            {
                Head(top, columns[index].Title, Span(columns, index), TextAnchor.MiddleRight);
            }

            _body = UiFactory.Panel(column, "TableBody", Color.clear);
            _body.GetComponent<Image>().raycastTarget = false;
            HudUi.Column(_body.gameObject, 0f, 0);
        }

        public static Vector2 Span(IReadOnlyList<(string Title, float From)> columns, int index) =>
            new Vector2(columns[index].From, index + 1 < columns.Count ? columns[index + 1].From : 1f);

        public void Show(IReadOnlyList<TableLine> lines)
        {
            _head.SetActive(lines.Count > 0);
            while (_rows.Count < lines.Count)
            {
                _rows.Add(new TableRow(_body, _columns));
            }

            for (int index = 0; index < _rows.Count; index++)
            {
                _rows[index].Show(index < lines.Count ? lines[index] : null);
            }
        }

        private static void Head(RectTransform top, string title, Vector2 across, TextAnchor align)
        {
            RectTransform area = SectionKit.Area(top, "Head", new Vector4(across.x, 0f, across.y, 1f), Vector4.zero);
            Text text = SectionKit.Write(area, title, 12f, align);
            text.color = UiPalette.Muted;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
        }
    }
}
