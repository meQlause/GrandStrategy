using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class AllLeversWindow
    {
        private readonly SectionContext _context;
        private readonly SheetWindow _window;
        private readonly WindowFoot _foot;
        private int _filter;

        public AllLeversWindow(Transform parent, SectionContext context)
        {
            _context = context;
            _window = new SheetWindow(parent, false);
            _window.Closed = () => context.Draft.Discard();
            _foot = _window.AddFoot();
            _foot.Apply.onClick.AddListener(Apply);
            _foot.Cancel.onClick.AddListener(Cancel);
        }

        public bool IsOpen => _window.IsOpen;

        public void Open()
        {
            _window.Open("semua_tuas", "Semua tuas");
            _window.Rewind();
            Refresh();
        }

        public void Hide() => _window.Hide();

        public void Refresh()
        {
            if (!IsOpen)
            {
                return;
            }

            _window.Clear();
            var names = LeverGroups.All.Select(group => group.Name).Prepend("Semua").ToList();
            ChipRow.Add(_window.Body, names, _filter, Choose);
            LeverTableRow.Head(_window.Body);
            var shown = _filter == 0 ? LeverGroups.All : new[] { LeverGroups.All[_filter - 1] };
            foreach ((string name, IReadOnlyList<string> targets) in shown)
            {
                Band(name);
                foreach (string target in targets)
                {
                    LeverTableRow.Add(_window.Body, _context, target);
                }
            }

            _window.ShowFoot(_foot, UiMetrics.IsWide || _context.Draft.Staged.Count > 0);
            LeverFooter.Show(_foot, _context);
        }

        private void Band(string name)
        {
            RectTransform block = SectionKit.Block(_window.Body, "Band", 28f);
            RectTransform well = SectionKit.Well(block, new Vector4(0f, 0f, 1f, 1f), Vector4.zero);
            Text title = LeverArt.Write(well, name, 14f, new Vector4(8f, 0f, 0f, 0f));
            title.font = UiFactory.FontOf(UiFontRole.Heading);
            title.color = UiPalette.BronzeLight;
        }

        private void Choose(int filter)
        {
            _filter = filter;
            _window.Rewind();
            Refresh();
        }

        private void Cancel()
        {
            _context.Draft.Discard();
            Refresh();
        }

        private void Apply()
        {
            if (_context.Draft.Apply())
            {
                _context.Refresh();
            }
        }
    }
}
