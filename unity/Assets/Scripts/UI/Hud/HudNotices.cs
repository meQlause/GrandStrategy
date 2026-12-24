using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudNotices
    {
        private const float Medal = 42f;
        private const int WideCards = 4;
        private const float WideRight = 248f;

        private readonly SectionContext _context;
        private readonly HudNoticeEvents _events;
        private RectTransform _root;

        public HudNotices(SectionContext context, HudNoticeEvents events)
        {
            _context = context;
            _events = events;
        }

        public RectTransform Root => _root;

        private static float CardWidth => UiMetrics.IsWide ? 262f : 176f;

        private static float CardHeight => UiMetrics.IsWide ? 52f : 46f;

        public void Build(Transform root)
        {
            float side = UiMetrics.IsWide ? 1f : 0f;
            float left = UiMetrics.IsWide ? -(WideRight + CardWidth) : 8f;
            float top = -(UiMetrics.TopBarHeight + (UiMetrics.IsWide ? 16f : 20f));
            var anchor = new Vector4(side, 1f, side, 1f);
            _root = SectionKit.Area(root, "Notices", anchor, new Vector4(left, top, left, top));
        }

        public void Refresh()
        {
            HudUi.Clear(_root);
            var notices = HudNoticeSources.Read(_context, _events);
            if (notices.Count == 0)
            {
                return;
            }

            if (UiMetrics.IsWide)
            {
                for (int index = 0; index < notices.Count && index < WideCards; index++)
                {
                    Card(notices[index], index * -(CardHeight + 7f));
                }

                return;
            }

            Card(notices[0], 0f);
            var rest = notices.Skip(1).Take(4).ToList();
            for (int index = 0; index < rest.Count; index++)
            {
                Round(rest[index], -CardHeight - 6f - (index * (Medal + 4f)));
            }
        }

        private void Card(HudNotice notice, float top)
        {
            Button card = LeverArt.Hit(_root, "Notice_" + notice.Title, notice.Open);
            UiSkin.Sliced(card.GetComponent<Image>(), notice.IsUrgent ? "kartu_kabar_penting" : "kartu_kabar");
            var box = new Vector4(0f, top - CardHeight, CardWidth, top);
            UiPlace.Set(card.GetComponent<RectTransform>(), Vector4.zero, box);
            Image medal = HudMedal.Add(card.transform, notice.Icon, 34f);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(medal.rectTransform, left, new Vector4(7f, -17f, 41f, 17f));
            Text title = LeverArt.Write(card.transform, notice.Title, 13f, new Vector4(48f, 20f, -4f, -3f));
            title.font = UiFactory.FontOf(UiFontRole.Strong);
            LeverArt.Write(card.transform, notice.Line, 11.5f, new Vector4(48f, 4f, -4f, -22f)).color = UiPalette.Muted;
        }

        private void Round(HudNotice notice, float top)
        {
            Button medal = HudMedal.Button(_root, "Notice_" + notice.Title, notice.Icon, notice.Open);
            var box = new Vector4(0f, top - Medal, Medal, top);
            UiPlace.Set(medal.GetComponent<RectTransform>(), Vector4.zero, box);
        }
    }
}
