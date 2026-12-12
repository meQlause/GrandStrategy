using GS.Core;

namespace GS.Data
{
    public sealed class WorldRules
    {
        public WorldRules(WeatherSetting weather, PopulationRules people, EconomyRules economy, PoliticsSetup politics)
        {
            Weather = weather;
            Population = people;
            Economy = economy;
            Politics = politics;
        }

        public WeatherSetting Weather { get; }

        public PopulationRules Population { get; }

        public EconomyRules Economy { get; }

        public PoliticsSetup Politics { get; }
    }
}
