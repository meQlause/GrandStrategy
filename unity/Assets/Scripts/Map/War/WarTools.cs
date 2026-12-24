using System;

namespace GS.Unity.Map
{
    internal sealed class WarTools
    {
        public WarStageConfig Config { get; set; }
        public WarUnits Units { get; set; }
        public FxRecipes Effects { get; set; }
        public WarSounds Sounds { get; set; }
        public RoutePlanner Routes { get; set; }
        public WarGrid Grid { get; set; }
        public ProvinceLayout Layout { get; set; }
        public Func<string> PlayerId { get; set; }
        public WarCities Cities { get; set; }
        public SeaSpots Sea { get; set; }
    }
}
