using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class CompareWindow
    {
        private const int Rows = 8;

        private static readonly string[] Filters = { "Output", "Peringkat", "Kekuatan", "Dagang" };

        private readonly SectionContext _context;
        private readonly SheetWindow _window;
        private int _filter;

        public CompareWindow(Transform parent, SectionContext context)
        {
            _context = context;
            _window = new SheetWindow(parent, false);
        }

        public bool IsOpen => _window.IsOpen;

        public void Open()
        {
            _window.Open("bandingkan", "Bandingkan negara");
            _window.Rewind();
            Refresh();
        }

        public void Hide() => _window.Hide();

        public void Refresh()
        {
            _window.Clear();
            ChipRow.Add(_window.Body, Filters, _filter, Choose);
            Chart();
            Table();
        }

        private void Choose(int filter)
        {
            _filter = filter;
            Refresh();
        }

        private void Chart()
        {
            string[] metrics = { ChartKeys.Output, ChartKeys.Rank, ChartKeys.Category("militer"), ChartKeys.Exports };
            ChartUnit[] units = { ChartUnit.Amount, ChartUnit.Rank, ChartUnit.Score, ChartUnit.Amount };
            string[] titles = { "Output sejak 2000", "Peringkat sejak 2000", "Kekuatan militer", "Ekspor sejak 2000" };
            var spec = new ChartSpec(titles[_filter], units[_filter]) { Height = 170f };
            LineChart.Add(_window.Body, spec, ChartData.Compare(_context, metrics[_filter]));
        }

        private void Table()
        {
            var columns = new[]
            {
                Bar("Output", ChartKeys.Output, ChartUnit.Amount),
                Bar("Militer", ChartKeys.Category("militer"), ChartUnit.Score),
                Bar("Stabilitas", ChartKeys.Stability, ChartUnit.Score),
                Bar("Teknologi", ChartKeys.Category("teknologi"), ChartUnit.Score),
                new NationColumn(
                    "Hubungan",
                    NationCell.Relation,
                    id => _context.Sim.Relations.Read(_context.Player, id).Value
                ),
                new NationColumn("Tren output", NationCell.Trend, id => 0.0),
            };
            NationTable table = NationTable.Create(_context, columns, Countries());
            table.Chosen = _context.Target;
            table.Picked = id =>
            {
                _context.Pick(id);
                Refresh();
            };
            table.Build(_window.Body);
        }

        private NationColumn Bar(string title, string metric, ChartUnit unit) =>
            new NationColumn(title, NationCell.Bar, id => ChartData.Latest(_context, id, metric)) { Unit = unit };

        private IReadOnlyList<string> Countries() =>
            new[] { _context.Player }
                .Concat(_context.Sim.NeighborsOf(_context.Player))
                .Concat(_context.Partners(_context.Player))
                .Distinct()
                .Take(Rows)
                .OrderByDescending(id => ChartData.Latest(_context, id, ChartKeys.Output))
                .ToList();
    }
}
