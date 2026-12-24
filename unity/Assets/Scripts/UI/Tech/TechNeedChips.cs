using System;
using System.Collections.Generic;
using System.Linq;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class TechNeedChips
    {
        private const float RowHeight = 20f;
        private const float Indent = 40f;

        public static void Add(RectTransform column, TechBoard board, string player, TechNode node, Action<int> open)
        {
            var groups = node.Needs.Where(group => group.Count > 0).ToList();
            for (int index = 0; index < groups.Count; index++)
            {
                RectTransform row = SectionKit.Block(column, "Need", RowHeight);
                if (index == 0)
                {
                    LeverArt.Write(row, "Butuh", 12.5f, Vector4.zero).color = UiPalette.Muted;
                }

                Alternatives(row, (board, player), groups[index], open);
            }
        }

        private static void Alternatives(
            RectTransform row,
            (TechBoard Board, string Player) view,
            IReadOnlyList<int> group,
            Action<int> open
        )
        {
            var whole = new Vector4(0f, 0f, 1f, 1f);
            RectTransform area = SectionKit.Area(row, "Row", whole, new Vector4(Indent, 0f, 0f, 0f));
            float share = 1f / group.Count;
            for (int index = 0; index < group.Count; index++)
            {
                TechNode need = view.Board.Tree.Nodes[group[index]];
                bool isKnown = view.Board.State(view.Player).Knows(need.Index);
                Color tone = isKnown ? UiPalette.BronzeFill : UiPalette.Line;
                Image edge = UiFactory.Panel(area, "Chip", tone).GetComponent<Image>();
                edge.raycastTarget = false;
                var slot = new Vector4(index * share, 0f, (index + 1) * share, 1f);
                UiPlace.Set(edge.rectTransform, slot, new Vector4(index > 0 ? 3f : 0f, 1f, 0f, -1f));
                Image fill = UiFactory.Panel(edge.transform, "Fill", UiPalette.Edge).GetComponent<Image>();
                fill.raycastTarget = false;
                UiPlace.Set(fill.rectTransform, whole, new Vector4(1f, 1f, -1f, -1f));
                string name = index > 0 ? "atau " + need.Name : need.Name;
                Text label = LeverArt.Write(edge.transform, name, 12.5f, new Vector4(6f, 0f, -4f, 0f));
                label.color = isKnown ? UiPalette.BronzeLight : UiPalette.Muted;
                label.resizeTextForBestFit = true;
                label.resizeTextMaxSize = label.fontSize;
                label.resizeTextMinSize = UiMetrics.Font(12f) - 4;
                TechNodeTile.Press(edge.rectTransform, "Need_" + need.TechId, () => open(need.Index));
            }
        }
    }
}
