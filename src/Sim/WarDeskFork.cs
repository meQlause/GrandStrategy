using GS.Core;

namespace GS.Sim
{
    internal sealed partial class WarDesk
    {
        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _governments = map.CopyEach(_governments, map.Fork);
            _decisions = map.Fork(_decisions);
            _awaiting = map.Copy(_awaiting);
        }
    }
}
