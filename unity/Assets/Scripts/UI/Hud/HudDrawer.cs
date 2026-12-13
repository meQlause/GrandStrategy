using System;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class HudDrawer
    {
        private readonly GameSession _session;
        private readonly HudPanels _panels;
        private readonly Action _closeOverlays;
        private readonly Action _showAdvisor;
        private GameObject _panel;

        public HudDrawer(GameSession session, HudPanels panels, Action closeOverlays, Action showAdvisor)
        {
            _session = session;
            _panels = panels;
            _closeOverlays = closeOverlays;
            _showAdvisor = showAdvisor;
        }

        public bool IsOpen => _panel.activeSelf;

        public void Build(Transform root)
        {
            RectTransform drawer = UiFactory.BorderedPanel(root, "Drawer", UiFactory.PaperPanel);
            HudUi.Anchor(drawer, 0.76f, 0.115f, 0.996f, 0.9f);
            HudUi.Column(drawer.gameObject, 8f, 12).childForceExpandHeight = true;
            Add(drawer, "Search", "Cari Negara (192)", () => _panels.World.OpenSearch());
            Add(drawer, "Log", "Log Kejadian", () => _panels.World.OpenLog());
            Add(drawer, "Chronicle", "Kronik Dunia", () => _panels.Chronicle.Open());
            Add(drawer, "Stats", "Statistik & Peringkat", () => _panels.Campaign.OpenStats());
            Add(drawer, "Gallery", "Animasi Kejadian (43)", () => _panels.Campaign.OpenClipGallery());
            UiFactory.ActionButton(drawer, "Advisor", "Saran Penasihat", _showAdvisor);
            Add(drawer, "PauseMenu", "Menu Jeda & Setelan", () => _panels.Campaign.OpenPauseMenu());
            UiFactory.ActionButton(drawer, "Save", "Simpan Cepat", () => _session.QuickSave());
            UiFactory.ActionButton(drawer, "Load", "Muat Cepat", () => _session.QuickLoad());
            UiFactory.ActionButton(drawer, "CloseDrawer", "Tutup", Hide, UiFactory.AccentGold);
            _panel = drawer.gameObject;
            _panel.SetActive(false);
        }

        public void Toggle()
        {
            bool next = !_panel.activeSelf;
            _closeOverlays();
            _panel.SetActive(next);
        }

        public void Hide()
        {
            _panel.SetActive(false);
        }

        private void Add(Transform drawer, string name, string caption, Action open)
        {
            UiFactory.ActionButton(
                drawer,
                name,
                caption,
                () =>
                {
                    _closeOverlays();
                    open();
                }
            );
        }
    }
}
