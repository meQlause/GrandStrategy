using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class CountryWindow
    {
        private readonly SectionContext _context;
        private readonly SheetWindow _window;

        public CountryWindow(Transform parent, SectionContext context)
        {
            _context = context;
            _window = new SheetWindow(parent, true);
            _window.Closed = () => context.Forget();
        }

        public bool IsOpen => _window.IsOpen;

        public void Open()
        {
            _window.Open("negara", _context.NameOf(_context.Country));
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
            CountryCard.Add(_window.Body, _context);
            SectionKit.Heading(_window.Body, "Dibanding kita");
            Versus("Output", ChartKeys.Output, ChartUnit.Dollar);
            Versus("Militer", ChartKeys.Category("militer"), ChartUnit.Score);
            Versus("Stabilitas", ChartKeys.Stability, ChartUnit.Score);
            DiplomacyRows.Add(_window.Body, _context);
            SpyRows.Add(_window.Body, _context);
        }

        private void Versus(string name, string metric, ChartUnit unit)
        {
            double theirs = ChartData.Latest(_context, _context.Country, metric);
            double ours = ChartData.Latest(_context, _context.Player, metric);
            double top = System.Math.Max(System.Math.Max(theirs, ours), 1e-9);
            var them = new BarValue(name + " mereka", theirs, (float)(theirs / top)) { Unit = unit };
            var mine = new BarValue(name + " kita", ours, (float)(ours / top)) { Unit = unit };
            BarRows.Share(_window.Body, them);
            BarRows.Share(_window.Body, mine);
        }
    }
}
