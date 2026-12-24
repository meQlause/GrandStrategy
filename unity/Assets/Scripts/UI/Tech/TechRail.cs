using System;
using System.Collections.Generic;
using System.Linq;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechRail
    {
        private const float RowHeight = 35f;
        private const float TextLeft = 34f;

        private readonly SectionContext _context;
        private readonly RectTransform _column;
        private readonly ScrollRect _scroll;

        public TechRail(RectTransform parent, SectionContext context)
        {
            _context = context;
            _column = UiFactory.ScrollBox(parent, "Rail", Color.clear, out _scroll);
            var layout = _column.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.spacing = 0f;
        }

        public RectTransform Root => _scroll.GetComponent<RectTransform>();

        public Action<int> Picked { get; set; }

        public static float ShareOf(TechBoard board, string countryId, int branch)
        {
            IReadOnlyList<int> all = board.Tree.InBranch(branch);
            TechState state = board.State(countryId);
            return all.Count > 0 ? all.Count(state.Knows) / (float)all.Count : 0f;
        }

        public static bool IsOpen(TechBoard board, int branch) => board.Tree.Branches[branch].OpensAt <= board.Year;

        public void Build(int chosen)
        {
            foreach (Transform child in _column)
            {
                UnityEngine.Object.Destroy(child.gameObject);
            }

            TechBoard board = _context.Sim.Tech;
            for (int branch = 0; branch < board.Tree.Branches.Count; branch++)
            {
                if (IsOpen(board, branch))
                {
                    Row(board, branch, branch == chosen);
                }
            }
        }

        private void Row(TechBoard board, int branch, bool isChosen)
        {
            TechBranch source = board.Tree.Branches[branch];
            TechFocus focus = board.State(_context.Player).FocusOf(branch);
            RectTransform block = SectionKit.Block(_column, "Rail_" + source.BranchId, RowHeight);
            Button hit = LeverArt.Hit(block, "Branch_" + source.BranchId, () => Picked?.Invoke(branch));
            UiFactory.Stretch(hit.GetComponent<RectTransform>());
            if (isChosen)
            {
                hit.GetComponent<Image>().color = UiPalette.Selected;
            }

            Image logo = UiFactory.Panel(hit.transform, "Logo", Color.white).GetComponent<Image>();
            TechIcons.Show(logo, source);
            logo.color = focus == TechFocus.Main ? UiPalette.BronzeLight : Tone(focus);
            logo.raycastTarget = false;
            logo.preserveAspect = true;
            UiPlace.Set(logo.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(8f, -9f, 26f, 9f));
            Text name = LeverArt.Write(hit.transform, source.ShortName, 13.5f, new Vector4(TextLeft, 8f, -20f, 0f));
            name.font = UiFactory.FontOf(UiFontRole.Label);
            if (focus == TechFocus.Main)
            {
                Image mark = LeverArt.Piece(hit.transform, "panah_naik");
                mark.color = UiPalette.BronzeLight;
                UiPlace.Set(mark.rectTransform, new Vector4(1f, 0.5f, 1f, 0.5f), new Vector4(-17f, -1f, -7f, 9f));
            }

            Bar(hit.transform, ShareOf(board, _context.Player, branch));
            SectionKit.Divider(block);
        }

        private static Color Tone(TechFocus focus) =>
            focus == TechFocus.Low ? UiPalette.Bronze * new Color(0.65f, 0.65f, 0.65f, 1f) : UiPalette.Bronze;

        private static void Bar(Transform row, float share)
        {
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            RectTransform groove = SectionKit.Area(row, "Groove", bottom, new Vector4(TextLeft, 5f, -7f, 8f));
            groove.GetComponent<Image>().color = UiPalette.Edge;
            Image bar = UiFactory.Panel(groove, "Bar", UiPalette.Bronze).GetComponent<Image>();
            bar.raycastTarget = false;
            TechNodeTile.Share(bar, share);
        }
    }
}
