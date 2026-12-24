using System;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class PauseSheet
    {
        private readonly PauseContext _context;
        private readonly SheetWindow _window;

        public PauseSheet(Transform root, PauseContext context)
        {
            _context = context;
            _window = new SheetWindow(root, true);
        }

        public bool IsOpen => _window.IsOpen;

        public void Open()
        {
            _context.Session.IsPaused = true;
            _window.Open("menu", "Menu jeda & setelan");
            Draw();
        }

        public void Hide() => _window.Hide();

        private void Draw()
        {
            _window.Clear();
            EraThemeAndAudio theme = _context.Theme;
            Row(("Resume", "buka_tutup", "Lanjutkan"), Hide);
            Row(("Sound", "propaganda", theme.SoundEnabled ? "Suara: nyala" : "Suara: mati"), ToggleSound);
            string graphics = theme.LowGraphicsMode ? "Grafis: rendah (hemat)" : "Grafis: tinggi";
            Row(("Gfx", "grafik", graphics), ToggleGraphics);
            Row(("Save", "kargo", "Simpan cepat"), () => _context.Session.QuickSave());
            Row(("Load", "daftar", "Muat cepat"), Load);
            Row(("Menu", "negara", "Menu utama"), Leave);
        }

        private void Row((string Name, string Icon, string Title) row, Action run) =>
            SheetList.Action(_window, row, run);

        private void ToggleSound()
        {
            _context.Theme.SoundEnabled = !_context.Theme.SoundEnabled;
            Draw();
        }

        private void ToggleGraphics()
        {
            bool isLow = !_context.Theme.LowGraphicsMode;
            _context.Theme.LowGraphicsMode = isLow;
            Fade.IsEnabled = !isLow;
            if (_context.Markers != null)
            {
                _context.Markers.LowGraphicsMode = isLow;
            }

            if (_context.LivingWorld != null)
            {
                _context.LivingWorld.LowGraphicsMode = isLow;
            }

            Draw();
        }

        private void Load()
        {
            _context.Session.QuickLoad();
            Hide();
        }

        private void Leave()
        {
            Hide();
            _context.ReturnToMenu?.Invoke();
        }
    }
}
