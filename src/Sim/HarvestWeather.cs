using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal sealed class HarvestWeather : Forkable
    {
        private const string Source = "harvest-weather";

        private readonly WeatherSetting _setting;
        private SeededRandom _random;

        public HarvestWeather(WeatherSetting setting, SeededRandom random)
        {
            _setting = setting;
            _random = random;
        }

        public void Apply(Country country)
        {
            double factor = _random.NextRange(_setting.Minimum, _setting.Maximum);
            country.Modifiers.Put(Source, _setting.RecipeId, factor, 0.0);
        }

        protected override void Rewire(ForkMap map)
        {
            _random = map.Fork(_random);
        }
    }
}
