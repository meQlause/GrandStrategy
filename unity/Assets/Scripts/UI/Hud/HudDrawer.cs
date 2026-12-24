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
        private SheetWindow _window;

        public HudDrawer(GameSession session, HudPanels panels, Action closeOverlays, Action showAdvisor)
        {
            _session = session;
            _panels = panels;
            _closeOverlays = closeOverlays;
            _showAdvisor = showAdvisor;
        }

        public bool IsOpen => _window.IsOpen;

        public void Build(Transform root)
        {
            _window = new SheetWindow(root, true);
            Add("mode_peta", "MapMode", "Mode peta", () => _panels.MapMode?.Invoke());
            Add("cari", "Search", "Cari negara", () => _panels.World.OpenSearch());
            Add("daftar", "Log", "Log kejadian", () => _panels.World.OpenLog());
            Add("kronik", "Chronicle", "Kronik dunia", () => _panels.Chronicle.Open());
            Add("peringkat", "Stats", "Statistik & peringkat", () => _panels.Campaign.OpenStats());
            Add("kejadian", "Gallery", "Animasi kejadian", () => _panels.Campaign.OpenClipGallery());
            Add("peringatan", "Advisor", "Saran penasihat", _showAdvisor);
            Add("menu", "PauseMenu", "Menu jeda & setelan", () => _panels.Campaign.OpenPauseMenu());
            Add("kargo", "Save", "Simpan cepat", () => _session.QuickSave());
            Add("buka_tutup", "Load", "Muat cepat", () => _session.QuickLoad());
        }

        public void Toggle()
        {
            bool isOpening = !_window.IsOpen;
            _closeOverlays();
            if (isOpening)
            {
                _window.Open("menu", "Lainnya");
            }
        }

        public void Hide()
        {
            _window.Hide();
        }

        private void Add(string icon, string name, string caption, Action open)
        {
            var spec = new ActionSpec(icon, caption, string.Empty)
            {
                Run = () =>
                {
                    _closeOverlays();
                    open();
                },
            };
            ActionRow.Add(_window.Body, spec, name);
        }
    }
}
