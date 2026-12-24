using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudWatch
    {
        private const float Folded = 134f;
        private const float Unfolded = 206f;
        private const float HeadHeight = 42f;
        private const float RowHeight = 40f;

        public const float WideWidth = 232f;

        private readonly SectionContext _context;
        private readonly HudWatchEvents _events;
        private RectTransform _panel;
        private RectTransform _rows;
        private bool _isOpen = UiMetrics.IsWide;

        public HudWatch(SectionContext context, HudWatchEvents events)
        {
            _context = context;
            _events = events;
        }

        public RectTransform Root => _panel;

        public void Build(Transform root)
        {
            _panel = UiFactory.Panel(root, "Watch", UiPalette.Panel);
            var side = new Vector4(0f, 0f, 0f, 1f);
            UiFrame.AddRule(_panel, side, new Vector4(0f, 0f, 2f, 0f), UiPalette.BronzeFill);
            UiFrame.AddRule(_panel, new Vector4(0f, 0f, 1f, 0f), new Vector4(0f, 0f, 0f, 2f), UiPalette.BronzeFill);
            Button head = LeverArt.Hit(_panel, "WatchToggle", Toggle);
            var top = new Vector4(0f, 1f, 1f, 1f);
            UiPlace.Set(head.GetComponent<RectTransform>(), top, new Vector4(0f, -HeadHeight, 0f, 0f));
            Image icon = LeverArt.Icon(head.transform, "daftar", UiPalette.Bronze);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(icon.rectTransform, left, new Vector4(12f, -9f, 30f, 9f));
            Text title = LeverArt.Write(head.transform, "Pantauan ▾", 14f, new Vector4(38f, 0f, 0f, 0f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            _rows = SectionKit.Area(_panel, "Rows", new Vector4(0f, 0f, 1f, 1f), new Vector4(8f, 6f, -8f, -HeadHeight));
            HudUi.Column(_rows.gameObject, 0f, 0);
            Refresh();
        }

        public void Refresh()
        {
            if (UiMetrics.IsWide)
            {
                RefreshWide();
                return;
            }

            float width = _isOpen ? Unfolded : Folded;
            float height = _isOpen ? HeadHeight + (4f * RowHeight) + 6f : HeadHeight;
            var corner = new Vector4(1f, 1f, 1f, 1f);
            float top = -UiMetrics.TopBarHeight;
            UiPlace.Set(_panel, corner, new Vector4(-width, top - height, 0f, top));
            _rows.gameObject.SetActive(_isOpen);
            if (!_isOpen || _context.Sim == null)
            {
                return;
            }

            HudUi.Clear(_rows);
            FillSummary();
        }

        private void FillSummary()
        {
            var war = _context.Session.ReadCountry(_context.Player)?.War;
            int provinces = _context.Sim.ProvincesOf(_context.Player).Count;
            var pacts = _context.Session.ReadCountry(_context.Player)?.Diplomacy;
            int treaties = pacts == null ? 0 : pacts.Allies.Count + pacts.TradePartners.Count;
            Row("provinsi", "Provinsi", provinces.ToString(), _events.Provinces);
            Row("militer", "Pasukan", war != null && war.AtWar ? "perang" : "damai", _events.Army);
            Row(
                "riset",
                "Riset berjalan",
                _context.Sim.ResearchDirections(_context.Player).Count.ToString(),
                _events.Research
            );
            Row("pakta_dagang", "Perjanjian", treaties.ToString(), _events.Treaties);
        }

        private void RefreshWide()
        {
            var right = new Vector4(1f, _isOpen ? 0f : 1f, 1f, 1f);
            float top = -UiMetrics.TopBarHeight;
            float low = _isOpen ? UiMetrics.BottomBarHeight : top - HeadHeight;
            UiPlace.Set(_panel, right, new Vector4(-WideWidth, low, 0f, top));
            _rows.gameObject.SetActive(_isOpen);
            if (_isOpen && _context.Sim != null)
            {
                HudUi.Clear(_rows);
                HudWatchList.Fill(_rows, _context, _events);
            }
        }

        private void Toggle()
        {
            _isOpen = !_isOpen;
            Refresh();
        }

        private void Row(string icon, string name, string value, Action open)
        {
            RectTransform block = SectionKit.Block(_rows, "Watch_" + name, RowHeight);
            Button hit = LeverArt.Hit(block, "Open_" + name, open);
            UiFactory.Stretch(hit.GetComponent<RectTransform>());
            Image image = LeverArt.Icon(hit.transform, icon, UiPalette.Bronze);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(image.rectTransform, left, new Vector4(4f, -8f, 20f, 8f));
            LeverArt.Write(hit.transform, name, 12.5f, new Vector4(28f, 0f, 0f, 0f));
            Text number = LeverArt.Write(hit.transform, value, 12.5f, new Vector4(0f, 0f, -4f, 0f));
            number.alignment = TextAnchor.MiddleRight;
            number.color = UiPalette.Muted;
            SectionKit.Divider(block);
        }
    }
}
