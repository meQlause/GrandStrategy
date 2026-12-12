using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal sealed class HarvestWeather
    {
        private const string Source = "harvest-weather";

        private readonly WeatherSetting _setting;
        private readonly SeededRandom _random;

        public HarvestWeather(WeatherSetting setting, SeededRandom random)
        {
            _setting = setting;
            _random = random;
        }

        public void Apply(Country country)
        {
            double factor = _random.NextRange(_setting.Minimum, _setting.Maximum);
            country.Modifiers.Put(new Modifier(Source, _setting.RecipeId, factor, 0.0));
        }
    }
}
