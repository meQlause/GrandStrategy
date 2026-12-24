namespace GS.Unity.Map
{
    internal sealed class CrisisTools
    {
        public CrisisStageConfig Config { get; set; }
        public CrisisPlaces Places { get; set; }
        public CrisisDraw Draw { get; set; }
        public CrisisZones Zones { get; set; }
        public FxRecipes Effects { get; set; }
        public WarUnits Units { get; set; }
        public RoutePlanner Routes { get; set; }
        public CrisisBudget Budget { get; set; }
        public PropRegistry Registry { get; set; }
    }
}
