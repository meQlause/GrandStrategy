using System.Collections.Generic;

namespace GS.Unity.Map
{
    internal sealed class CityLayout
    {
        private CityLayout(CityPlot plot)
        {
            Plot = plot;
        }

        public CityPlot Plot { get; }
        public List<CityStreet> Streets { get; private set; }
        public List<CityLot> Lots { get; private set; }
        public List<GiantSite> Giants { get; private set; }
        public DirectionField Field { get; private set; }
        public List<ShoreLine> Shores { get; private set; }

        public static CityLayout Build(CityPlot plot, RouteBook routes)
        {
            CityFormConfig config = plot.Config;
            IReadOnlyList<CityStreet> roads = new TrunkPlanner(plot, routes).Roads;
            var field = new DirectionField(plot.Ground, config.field, plot.Metro, roads);
            List<CityStreet> streets = new StreetGrower(plot, field, roads).Streets;
            streets.ForEach(street => street.Measure(plot.Ground));
            return new CityLayout(plot)
            {
                Field = field,
                Streets = streets,
                Giants = new GiantPlanner(plot).Find(streets, config.streets.widths[(int)StreetKind.Trunk]),
                Lots = new LotPlanner(plot, field, streets).Lots,
                Shores = ShoreFinder.Find(plot),
            };
        }
    }
}
