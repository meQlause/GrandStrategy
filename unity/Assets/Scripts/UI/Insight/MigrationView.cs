using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class MigrationView : IInsightView
    {
        private const int Most = 4;

        private readonly SectionContext _context;
        private readonly FactBoxes _totals;
        private readonly InsightTable _flows;

        public MigrationView(RectTransform column, SectionContext context)
        {
            _context = context;
            SectionKit.Heading(column, "Perpindahan penduduk setahun");
            _totals = new FactBoxes(column, "Datang", "Pergi", "Selisih");
            _flows = new InsightTable(column, "Negara", ("Sebab", 0.36f), ("Orang", 0.7f));
        }

        public void Show(NationCard card)
        {
            double came = card.Migration?.Received ?? 0.0;
            double left = card.Migration?.Left ?? 0.0;
            _totals.Show(0, InsightRules.People(came), Part(came, card.People));
            _totals.Show(1, InsightRules.People(left), Part(left, card.People));
            Color tone = HudNumbers.Tone(came - left, false);
            _totals.Show(2, (Signed(came - left), Part(came - left, card.People)), tone);
            _flows.Show(Flows(card.Migration));
        }

        private List<TableLine> Flows(MigrationReading reading)
        {
            var came = (reading?.Incoming ?? new MigrationFlow[0]).Select(flow => (Flow: flow, IsArrival: true));
            var left = (reading?.Outgoing ?? new MigrationFlow[0]).Select(flow => (Flow: flow, IsArrival: false));
            return came.Concat(left).OrderByDescending(item => item.Flow.People).Take(Most).Select(Line).ToList();
        }

        private TableLine Line((MigrationFlow Flow, bool IsArrival) item)
        {
            string other = item.IsArrival ? item.Flow.Origin : item.Flow.Target;
            double people = item.IsArrival ? item.Flow.People : -item.Flow.People;
            string cause = item.Flow.IsRefugee ? "Mengungsi" : InsightRules.NameOf(item.Flow.Cause);
            return new TableLine(
                (item.IsArrival ? "Dari " : "Ke ") + _context.NameOf(other),
                new TableCell(cause, null, UiPalette.Muted),
                new TableCell(Signed(people), null, HudNumbers.Tone(people, false))
            )
            {
                Flag = _context.Map.Colors.Of(other),
            };
        }

        private static string Signed(double people) =>
            (people > 0.0 ? "+" : string.Empty) + InsightRules.People(people);

        private static string Part(double people, double whole) =>
            ChartFormat.Value(ChartUnit.Percent, whole > 0.0 ? people / whole : 0.0) + " warga";
    }
}
