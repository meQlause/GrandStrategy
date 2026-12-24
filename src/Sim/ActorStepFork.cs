using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ActorStep
    {
        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _sources = map.Copy(_sources);
            _leaders = map.Fork(_leaders);
            _governments = map.CopyEach(_governments, map.Fork);
            _events = map.CopyEach(_events, list => list.ToList());
            _decisions = map.Fork(_decisions);
            _diplomacy = map.Fork(_diplomacy);
            _war = map.Fork(_war);
            Automation = map.Fork(Automation);
            LeaveManualWarsAlone();
        }
    }
}
