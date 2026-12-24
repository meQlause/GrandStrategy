using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ProvinceEconomy
    {
        protected override void Rewire(ForkMap map)
        {
            _war = map.Fork(_war);
            _homes = map.CopyEach((Dictionary<string, Country>)_homes, map.Fork);
            _life = map.Fork(_life);
            _choices = map.Copy(_choices);
            _overrides = map.Copy(_overrides);
            _sampleBuffer = new List<ProvinceSample>();
        }
    }
}
