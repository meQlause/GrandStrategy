using System;
using GS.Unity.Audio;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class PauseSheet
    {
        private const string Reason = "menu";

        private readonly PauseContext _context;
        private readonly SheetWindow _window;

        public PauseSheet(Transform root, PauseContext context)
        {
            _context = context;
            _window = new SheetWindow(root, true) { Closed = () => context.Session.Release(Reason) };
        }

        public bool IsOpen => _window.IsOpen;

        public void Open()
        {
            _context.Session.Hold(Reason);
            _window.Open("menu", "Menu jeda & setelan");
            Draw();
        }

        public void Hide() => _window.Hide();

        private void Draw()
        {
            _window.Clear();
            EraThemeAndAudio theme = _context.Theme;
            Row(("Resume", "buka_tutup", "Lanjutkan"), Hide);
            Row(("Music", "propaganda", SoundSettings.IsMusicOn ? "Musik: nyala" : "Musik: mati"), ToggleMusic);
            string effects = SoundSettings.IsEffectsOn ? "Efek suara: nyala" : "Efek suara: mati";
            Row(("Sound", "propaganda", effects), ToggleEffects);
            string graphics = theme.LowGraphicsMode ? "Grafis: rendah (hemat)" : "Grafis: tinggi";
            Row(("Gfx", "grafik", graphics), ToggleGraphics);
            Row(("Save", "kargo", "Simpan cepat"), Save);
            Row(("Load", "daftar", "Muat cepat"), Load);
            Row(("Menu", "negara", "Menu utama"), Leave);
        }

        private void Row((string Name, string Icon, string Title) row, Action run) =>
            SheetList.Action(_window, row, run);

        private void Save()
        {
            UiSound.Cue("menu:simpan");
            _context.Session.QuickSave();
        }

        private void ToggleMusic()
        {
            SoundSettings.IsMusicOn = !SoundSettings.IsMusicOn;
            Draw();
        }

        private void ToggleEffects()
        {
            SoundSettings.IsEffectsOn = !SoundSettings.IsEffectsOn;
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
