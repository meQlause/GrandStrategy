namespace GS.Unity.Map
{
    internal static class CityRoads
    {
        public static bool IsAlive(CityRoute route, ICityGround ground, CityJob job)
        {
            return IsBorn(route.Start, ground, job) && IsBorn(route.End, ground, job);
        }

        private static bool IsBorn(Metro metro, ICityGround ground, CityJob job)
        {
            return job.TryScene(ground.SeatAt(metro.Spot), out CityScene scene)
                && (metro.Tier > 0 || scene.Inside(ground.CostAt(metro.Spot)) > 0f);
        }
    }
}
