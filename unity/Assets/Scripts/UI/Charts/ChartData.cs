using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Sim;

namespace GS.Unity.UI
{
    internal static class ChartData
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            { "barang_industri", "Industri" },
            { "kelas_menengah", "Kelas menengah" },
            { "elite_bisnis", "Elite bisnis" },
            { "bahan_bakar", "Bahan bakar" },
            { "pertahanan_udara", "Pertahanan udara" },
        };

        public static string Name(string id)
        {
            if (Names.TryGetValue(id, out string known))
            {
                return known;
            }

            string plain = id.Replace('_', ' ');
            return plain.Length > 0 ? char.ToUpper(plain[0], CultureInfo.InvariantCulture) + plain.Substring(1) : plain;
        }

        public static ChartSeries Series(SectionContext context, string metric, string label) =>
            new ChartSeries(label, context.Sim.Chart(context.Country, metric));

        public static ChartSeries World(SectionContext context, string metric, string label) =>
            new ChartSeries(label, context.Sim.Chart(ChartKeys.World, metric));

        public static BarValue Stat(SectionContext context, string name, string metric, ChartUnit unit)
        {
            ChartSeries series = Series(context, metric, name);
            var value = new BarValue(name, series.Last, (float)series.Last) { Unit = unit };
            if (series.Points.Count > 1)
            {
                value.Change = series.Change;
            }

            return value;
        }

        public static IReadOnlyList<string> Peers(SectionContext context, int count)
        {
            var peers = new List<string> { context.Country };
            var near = context
                .Sim.NeighborsOf(context.Country)
                .OrderByDescending(id => Latest(context, id, ChartKeys.Output));
            peers.AddRange(near.Concat(context.Partners(context.Country)).Distinct().Take(count - 1));
            return peers;
        }

        public static IReadOnlyList<ChartSeries> Compare(SectionContext context, string metric) =>
            Peers(context, 4).Select(id => new ChartSeries(context.NameOf(id), context.Sim.Chart(id, metric))).ToList();

        public static double Latest(SectionContext context, string countryId, string metric)
        {
            IReadOnlyList<ChartPoint> points = context.Sim.Chart(countryId, metric);
            return points.Count > 0 ? points[points.Count - 1].Value : 0.0;
        }

        public static IReadOnlyList<string> Prefixed(SectionContext context, string prefix) =>
            context.Sim.Stocks.Select(stock => stock.StockId).Where(id => Has(context, prefix + id)).ToList();

        public static bool Has(SectionContext context, string metric) =>
            context.Sim.Chart(context.Country, metric).Count > 0;
    }
}
