using System;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class LegacyWindow
    {
        private readonly SectionContext _context;
        private readonly SheetWindow _window;

        public LegacyWindow(Transform root, SectionContext context)
        {
            _context = context;
            _window = new SheetWindow(root, false);
        }

        public bool IsOpen => _window.IsOpen;

        public Action<LegacyMode> Replay { get; set; }

        public Action Leave { get; set; }

        public void Hide() => _window.Hide();

        public void Open(LegacyMode mode, string story = "")
        {
            if (_context.Sim == null || _context.Session.IsBusy)
            {
                return;
            }

            _window.Clear();
            _window.Open(mode == LegacyMode.Fallen ? "peringatan" : "peringkat", Title(mode));
            _window.Rewind();
            if (mode == LegacyMode.Fallen)
            {
                FallenBanner.Add(_window.Body, _context.NameOf(_context.Player) + " runtuh", story);
            }

            LegacyView.Build(_window.Body, _context, _context.Session.LatestYear?.Year ?? 2000);
            if (mode != LegacyMode.Now)
            {
                Farewell(mode);
            }
        }

        private static string Title(LegacyMode mode)
        {
            switch (mode)
            {
                case LegacyMode.Ending:
                    return "Akhir kampanye";
                case LegacyMode.Fallen:
                    return "Permainan selesai";
                default:
                    return "Warisan sampai tahun ini";
            }
        }

        private void Farewell(LegacyMode mode)
        {
            bool isFallen = mode == LegacyMode.Fallen;
            SectionKit.Heading(_window.Body, "Setelah ini");
            string stay = isFallen ? "Lihat dunia sesudahnya" : "Lanjut bermain";
            SheetList.Action(_window, ("Stay", "buka_tutup", stay), Hide);
            SheetList.Action(_window, ("Replay", "kejadian", "Putar animasi penutup"), () => Replay?.Invoke(mode));
            SheetList.Action(_window, ("ToMenu", "negara", "Menu utama"), Go);
        }

        private void Go()
        {
            Hide();
            Leave?.Invoke();
        }
    }
}
