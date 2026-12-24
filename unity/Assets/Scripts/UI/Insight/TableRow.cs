using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TableRow
    {
        private const float Size = 13f;
        private const float BarShare = 0.5f;

        private readonly GameObject _root;
        private readonly Image _icon;
        private readonly Image _back;
        private readonly Text _name;
        private readonly Button _hit;
        private readonly List<(RectTransform Track, RectTransform Fill, Text Value)> _cells =
            new List<(RectTransform, RectTransform, Text)>();
        private Action _open;

        public TableRow(RectTransform body, IReadOnlyList<(string Title, float From)> columns)
        {
            RectTransform row = SectionKit.Block(body, "Line", UiMetrics.IsWide ? 29f : 36f);
            _root = row.gameObject;
            _back = row.GetComponent<Image>();
            SectionKit.Divider(row);
            _hit = LeverArt.Hit(row, "Open", () => _open?.Invoke());
            UiFactory.Stretch(_hit.GetComponent<RectTransform>());
            _icon = LeverArt.Icon(row, "provinsi", UiPalette.Bronze);
            UiPlace.Set(_icon.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(2f, -8f, 18f, 8f));
            var left = new Vector4(0f, 0f, columns[0].From, 1f);
            _name = SectionKit.Write(SectionKit.Area(row, "Name", left, new Vector4(25f, 0f, 0f, 0f)), "", Size);
            _name.resizeTextMaxSize = _name.fontSize;
            _name.resizeTextMinSize = UiMetrics.Font(12f) - 3;
            _name.resizeTextForBestFit = true;
            for (int index = 0; index < columns.Count; index++)
            {
                _cells.Add(Cell(row, InsightTable.Span(columns, index)));
            }

            _hit.transform.SetAsLastSibling();
        }

        public void Show(TableLine line)
        {
            _root.SetActive(line != null);
            if (line == null)
            {
                return;
            }

            _open = line.Open;
            _hit.gameObject.SetActive(line.Open != null);
            _back.color = line.IsMine ? UiPalette.Selected : Color.clear;
            _name.text = line.Name;
            _name.color = line.IsMine ? UiPalette.BronzeLight : UiPalette.Text;
            Mark(line);
            for (int index = 0; index < _cells.Count; index++)
            {
                Fill(_cells[index], line.Cells[index]);
            }
        }

        private void Mark(TableLine line)
        {
            bool hasFlag = line.Flag.HasValue;
            _icon.preserveAspect = !hasFlag;
            if (hasFlag)
            {
                _icon.sprite = null;
                _icon.color = line.Flag.Value;
                return;
            }

            UiSkin.Simple(_icon, "Ikon/" + line.Icon);
            _icon.color = UiPalette.Bronze;
        }

        private static void Fill((RectTransform Track, RectTransform Fill, Text Value) cell, TableCell value)
        {
            cell.Track.gameObject.SetActive(value.Share.HasValue);
            HudUi.Anchor(cell.Fill, 0f, 0f, Mathf.Clamp01((float)(value.Share ?? 0.0)), 1f);
            cell.Value.text = value.Text;
            cell.Value.color = value.Tone ?? UiPalette.Text;
        }

        private static (RectTransform Track, RectTransform Fill, Text Value) Cell(RectTransform row, Vector2 across)
        {
            var anchors = new Vector4(across.x, 0f, across.y, 1f);
            RectTransform area = SectionKit.Area(row, "Cell", anchors, Vector4.zero);
            RectTransform track = UiFactory.Panel(area, "Track", Color.white);
            UiSkin.Sliced(track.GetComponent<Image>(), "batang_alur");
            UiPlace.Set(track, new Vector4(0f, 0.5f, BarShare, 0.5f), new Vector4(10f, -4f, 0f, 4f));
            RectTransform fill = UiFactory.Panel(track, "Fill", Color.white);
            UiSkin.Sliced(fill.GetComponent<Image>(), "batang_isi");
            fill.GetComponent<Image>().color = ChartColors.Pick(0);
            Text value = SectionKit.Write(area, string.Empty, Size, TextAnchor.MiddleRight);
            value.font = UiFactory.FontOf(UiFontRole.Strong);
            value.horizontalOverflow = HorizontalWrapMode.Overflow;
            return (track, fill, value);
        }
    }
}
