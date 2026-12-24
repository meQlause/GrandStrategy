using System;
using System.Collections.Generic;
using System.Linq;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechOverview
    {
        private const int Columns = 3;
        private const float CellHeight = 59f;
        private const float WideCell = 84f;
        private const float TextLeft = 46f;
        private const float TrackWidth = 90f;

        private readonly SectionContext _context;
        private readonly RectTransform _column;
        private readonly ScrollRect _scroll;
        private readonly Dictionary<int, Image> _bars = new Dictionary<int, Image>();

        public TechOverview(RectTransform parent, SectionContext context)
        {
            _context = context;
            _column = UiFactory.ScrollBox(parent, "Overview", Color.clear, out _scroll);
            var layout = _column.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.spacing = 0f;
        }

        public RectTransform Root => _scroll.GetComponent<RectTransform>();

        public Action<int> Picked { get; set; }

        public Action<int, TechFocus> Focused { get; set; }

        private TechBoard Board => _context.Sim.Tech;

        public void Build()
        {
            _bars.Clear();
            foreach (Transform child in _column)
            {
                UnityEngine.Object.Destroy(child.gameObject);
            }

            List<int> shown = Enumerable
                .Range(0, Board.Tree.Branches.Count)
                .Where(branch => TechRail.IsOpen(Board, branch))
                .ToList();
            int rows = (shown.Count + Columns - 1) / Columns;
            for (int row = 0; row < rows; row++)
            {
                RectTransform block = SectionKit.Block(_column, "Row", UiMetrics.IsWide ? WideCell : CellHeight);
                for (int column = 0; column < Columns && (column * rows) + row < shown.Count; column++)
                {
                    Cell(block, column, shown[(column * rows) + row]);
                }
            }
        }

        public void Tick()
        {
            foreach (KeyValuePair<int, Image> bar in _bars)
            {
                TechNodeTile.Share(bar.Value, (float)Board.Progress(_context.Player, bar.Key));
            }
        }

        private void Cell(RectTransform row, int column, int branch)
        {
            const float Share = 1f / Columns;
            var place = new Vector4(column * Share, 0f, (column + 1) * Share, 1f);
            RectTransform cell = SectionKit.Area(row, "Cell", place, new Vector4(4f, 0f, -12f, 0f));
            SectionKit.Divider(cell);
            TechBranch source = Board.Tree.Branches[branch];
            TechState state = Board.State(_context.Player);
            Button hit = LeverArt.Hit(cell, "Open_" + source.BranchId, () => Picked?.Invoke(branch));
            var body = new Vector4(0f, 0f, -TrackWidth - 6f, 0f);
            UiPlace.Set(hit.GetComponent<RectTransform>(), new Vector4(0f, 0f, 1f, 1f), body);
            Image medal = LeverArt.Piece(hit.transform, "medali");
            UiPlace.Set(medal.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(0f, -18f, 36f, 18f));
            bool isMain = state.FocusOf(branch) == TechFocus.Main;
            Color tone = isMain ? UiPalette.BronzeLight : UiPalette.Bronze;
            TechIcons.Show(TechNodeTile.Logo(medal.transform, tone), source);
            Lines(hit.transform, source, state.Target(branch));
            Track(cell, branch, state.FocusOf(branch));
        }

        private void Lines(Transform cell, TechBranch source, int target)
        {
            var middle = new Vector4(0f, 0.5f, 1f, 0.5f);
            RectTransform head = SectionKit.Area(cell, "Name", middle, new Vector4(TextLeft, 7f, 0f, 26f));
            Text name = SectionKit.Write(head, source.Name, 14f);
            name.font = UiFactory.FontOf(UiFontRole.Strong);
            Shrink(name);
            RectTransform under = SectionKit.Area(cell, "Now", middle, new Vector4(TextLeft, -19f, 0f, 7f));
            string now = target >= 0 ? Board.Tree.Nodes[target].Name : "Menunggu cabang lain";
            Text line = SectionKit.Write(under, now, 12.5f);
            line.color = UiPalette.Muted;
            line.lineSpacing = 0.84f;
            Shrink(line);
            RectTransform groove = SectionKit.Area(cell, "Groove", middle, new Vector4(TextLeft, -24f, 0f, -20.5f));
            groove.GetComponent<Image>().color = UiPalette.Edge;
            if (target >= 0)
            {
                Color tone = HudStyle.Current.Of(TechNodeTile.ActiveTone);
                Image bar = UiFactory.Panel(groove, "Bar", tone).GetComponent<Image>();
                bar.raycastTarget = false;
                TechNodeTile.Share(bar, (float)Board.Progress(_context.Player, target));
                _bars[target] = bar;
            }
        }

        private static void Shrink(Text text)
        {
            text.resizeTextForBestFit = true;
            text.resizeTextMaxSize = text.fontSize;
            text.resizeTextMinSize = UiMetrics.Font(12f) - 3;
            text.verticalOverflow = VerticalWrapMode.Truncate;
        }

        private void Track(RectTransform cell, int branch, TechFocus focus)
        {
            var right = new Vector4(1f, 0.5f, 1f, 0.5f);
            RectTransform track = SectionKit.Area(cell, "Track", right, new Vector4(-TrackWidth, -12f, 0f, 27f));
            TechFocusTrack.Add(track, focus, level => Focused?.Invoke(branch, level));
            RectTransform under = SectionKit.Area(cell, "Level", right, new Vector4(-TrackWidth, -24f, 0f, -6f));
            Text label = SectionKit.Write(under, TechText.Level((int)focus), 13f, TextAnchor.MiddleCenter);
            label.color = focus == TechFocus.Main ? UiPalette.BronzeLight : UiPalette.Muted;
        }
    }
}
