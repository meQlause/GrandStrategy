using System;

namespace GS.Unity.UI
{
    internal sealed class LeverPanel
    {
        private readonly SectionContext _context;
        private readonly ScreenWindow _window;
        private readonly Action _onApplied;

        public LeverPanel(SectionContext context, ScreenWindow window, Action onApplied)
        {
            _context = context;
            _window = window;
            _onApplied = onApplied;
            _window.Foot.Apply.onClick.AddListener(ApplyStaged);
            _window.Foot.Cancel.onClick.AddListener(Cancel);
        }

        public void Show(int screen, int tab)
        {
            HudUi.Clear(_window.Left);
            HudUi.Clear(_window.Right);
            if (_context.Sim == null)
            {
                return;
            }

            SectionCatalog.Build(new SectionSlot(screen, tab, ColumnSide.Left), _window.Left, _context);
            SectionCatalog.Build(new SectionSlot(screen, tab, ColumnSide.Right), _window.Right, _context);
            ShowFoot();
        }

        public void Discard()
        {
            _context.Draft.Discard();
            _context.Forget();
        }

        private void ShowFoot()
        {
            if (_context.Draft.Staged.Count == 0)
            {
                _window.HideFoot();
                return;
            }

            _window.ShowFoot(string.Empty);
            LeverFooter.Show(_window.Foot, _context);
        }

        private void Cancel()
        {
            Discard();
            _context.Refresh();
        }

        private void ApplyStaged()
        {
            if (_context.Draft.Apply())
            {
                _onApplied?.Invoke();
                _context.Refresh();
            }
        }
    }
}
