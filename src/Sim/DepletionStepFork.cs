using GS.Core;

namespace GS.Sim
{
    internal sealed partial class DepletionStep
    {
        protected override void Rewire(ForkMap map)
        {
            _initial = map.CopyEach(_initial, map.Copy);
            _remaining = map.CopyEach(_remaining, map.Copy);
        }
    }
}
