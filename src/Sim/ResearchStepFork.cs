using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ResearchStep
    {
        protected override void Rewire(ForkMap map)
        {
            _fallback = map.Fork(_fallback);
            _states = map.CopyEach(_states, map.Fork);
            _breakthroughs = map.Copy(_breakthroughs);
            _leaders = map.Copy(_leaders);
            _powers = map.Copy(_powers);
        }
    }
}
