using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ProvinceIntegrationBook
    {
        protected override void Rewire(ForkMap map)
        {
            _policies = map.Copy(_policies);
            _annexedYear = map.Copy(_annexedYear);
            _owners = map.Copy(_owners);
            _profiles = map.CopyEach(_profiles, map.Fork);
        }
    }
}
