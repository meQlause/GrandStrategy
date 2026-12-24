using GS.Core;

namespace GS.Sim
{
    internal sealed partial class WarStep
    {
        protected override void Rewire(ForkMap map)
        {
            _field = map.Fork(_field);
        }
    }
}
