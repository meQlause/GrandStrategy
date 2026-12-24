namespace GS.Unity.Map
{
    internal static class CityBuilder
    {
        public static void Build(CityLayout layout, CityJob job)
        {
            var shapes = new ShapeBuilder(layout.Plot.Config.shapes);
            new StreetPainter(layout, job).Paint();
            new LotPainter(layout, job, shapes).Paint();
            new GiantPainter(layout, job, shapes).Paint();
            new TrackPainter(layout, job).Paint();
            new ShorePainter(layout, job).Paint();
            new SeaTownPainter(layout, job, shapes).Paint();
        }

        public static void BuildNature(ICityGround ground, CityFormConfig config, RouteBook routes, CityJob job)
        {
            var nature = new NatureGround(ground, config.nature);
            nature.AddRoads(routes, job.Window, job);
            new NaturePainter(ground, config.nature, nature, job).Paint();
            new VillagePainter(ground, config, nature, job).Paint();
        }
    }
}
