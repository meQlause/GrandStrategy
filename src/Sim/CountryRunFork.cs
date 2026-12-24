using GS.Core;

namespace GS.Sim
{
    internal sealed partial class CountryRun
    {
        protected override void Rewire(ForkMap map)
        {
            _country = map.Fork(_country);
            _models = map.Fork(_models);
            _desk = map.Fork(_desk);
            _weather = map.Fork(_weather);
            _population = map.Fork(_population);
        }
    }
}
