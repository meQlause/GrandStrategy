using System;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechWindowHead
    {
        private const string Title = "Pohon riset";
        private const string Hint = "Peneliti tetap sama banyak, takik hanya membagi waktu mereka.";
        private const float TitleLeft = 54f;
        private const float ButtonWidth = 112f;

        private readonly RectTransform _branch;

        public TechWindowHead(RectTransform root, float height)
        {
            var top = new Vector4(0f, 1f, 1f, 1f);
            RectTransform head = SectionKit.Area(root, "Head", top, new Vector4(0f, -height, 0f, 0f));
            Image medal = LeverArt.Piece(head, "medali");
            UiPlace.Set(medal.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(12f, -18f, 48f, 18f));
            UiSkin.Simple(TechNodeTile.Logo(medal.transform, UiPalette.Bronze), "Ikon/riset");
            Text title = LeverArt.Write(head, Title, 16f, new Vector4(TitleLeft, 0f, 0f, 0f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            float left = TitleLeft + (title.preferredWidth / UiMetrics.Scale) + 14f;
            All = UiFactory.ActionButton(head, "All", "Semua cabang", null, null, null, UiMetrics.Font(13.5f));
            var side = new Vector4(0f, 0f, 0f, 1f);
            UiPlace.Set(All.GetComponent<RectTransform>(), side, new Vector4(left, 6f, left + ButtonWidth, -8f));
            Close = LeverArt.Hit(head, "Close", null);
            var end = new Vector4(1f, 0f, 1f, 1f);
            UiPlace.Set(Close.GetComponent<RectTransform>(), end, new Vector4(-54f, 0f, -4f, 0f));
            Image cross = LeverArt.Icon(Close.transform, "tutup", Color.white);
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            UiPlace.Set(cross.rectTransform, middle, new Vector4(-9f, -9f, 9f, 9f));
            var rest = new Vector4(left + ButtonWidth + 16f, 0f, -58f, 0f);
            _branch = SectionKit.Area(head, "Branch", new Vector4(0f, 0f, 1f, 1f), rest);
            UiFrame.AddRule(head, new Vector4(0f, 0f, 1f, 0f), new Vector4(6f, 0f, -6f, 2f), UiPalette.BronzeFill);
        }

        public Button All { get; }

        public Button Close { get; }

        public Action<TechFocus> Focused { get; set; }

        public void Show(TechBoard board, string player, TechWindowState state)
        {
            foreach (Transform child in _branch)
            {
                UnityEngine.Object.Destroy(child.gameObject);
            }

            UiFactory.SetButtonActive(All, state.IsOverview);
            if (state.IsOverview)
            {
                LeverArt.Write(_branch, Hint, 13f, Vector4.zero).color = UiPalette.Muted;
                return;
            }

            TechBranch branch = board.Tree.Branches[state.Branch];
            Image logo = UiFactory.Panel(_branch, "Logo", Color.white).GetComponent<Image>();
            TechIcons.Show(logo, branch);
            logo.color = UiPalette.BronzeLight;
            logo.preserveAspect = true;
            UiPlace.Set(logo.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(0f, -10f, 20f, 10f));
            Text name = LeverArt.Write(_branch, branch.Name, 15f, new Vector4(27f, 0f, 0f, 0f));
            name.font = UiFactory.FontOf(UiFontRole.Heading);
            name.color = UiPalette.BronzeLight;
            Track(27f + (name.preferredWidth / UiMetrics.Scale) + 16f, board.State(player).FocusOf(state.Branch));
        }

        private void Track(float left, TechFocus focus)
        {
            var side = new Vector4(0f, 0f, 0f, 1f);
            RectTransform word = SectionKit.Area(_branch, "Focus", side, new Vector4(left, 0f, left + 40f, 0f));
            Text label = SectionKit.Write(word, "Fokus", 13.5f);
            label.color = UiPalette.Muted;
            RectTransform track = SectionKit.Area(_branch, "Track", side, new Vector4(left + 42f, 0f, left + 144f, 0f));
            TechFocusTrack.Add(track, focus, level => Focused?.Invoke(level));
            RectTransform area = SectionKit.Area(_branch, "Level", side, new Vector4(left + 152f, 0f, left + 220f, 0f));
            SectionKit.Write(area, TechText.Level((int)focus), 13.5f).font = UiFactory.FontOf(UiFontRole.Strong);
        }
    }
}
